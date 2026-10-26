using Pgvector.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Configurations;
using Presentation.Extensions;
using Presentation.Extensions.AutofacDependencies;
using Presentation.Extensions.AutoMapper;
using Presentation.Models.Configurations;
using Presentation.Services.Hubs;
using Presentation.Services.Initialization;

var builder = WebApplication.CreateBuilder(args);

#region Configuration

var currentDirectory = builder.Environment.ContentRootPath;
var environmentName = builder.Environment.EnvironmentName;

builder.Configuration
    .SetBasePath(currentDirectory)
    .AddJsonFile("appsettings.json", false, true)
    .AddJsonFile($"appsettings.{environmentName}.json", true, true)
    .AddEnvironmentVariables();

#endregion Configuration

#region AppSettings Configuration

builder.Services.Configure<JwtConfiguration>(
    builder.Configuration.GetSection("Jwt"));

builder.Services.Configure<GoogleOAuthConfiguration>(
    builder.Configuration.GetSection("GoogleOAuth"));

builder.Services.Configure<SupabaseConfiguration>(
    builder.Configuration.GetSection("Supabase"));

builder.Services.Configure<InternalApiConfiguration>(
    builder.Configuration.GetSection("InternalApi"));

builder.Services.Configure<AiModuleConfiguration>(
    builder.Configuration.GetSection(AiModuleConfiguration.SectionName));

builder.Services.Configure<BootstrapAdminOptions>(
    builder.Configuration.GetSection(BootstrapAdminOptions.SectionName));
builder.Services.AddScoped<IdentityBootstrapSeeder>();

#endregion AppSettings Configuration

#region Supabase Client Registration

builder.Services.AddSingleton<Supabase.Client>(sp =>
{
    var config = sp.GetRequiredService<IOptions<SupabaseConfiguration>>().Value;
    return new Supabase.Client(config.Url, config.Key);
});

#endregion Supabase Client Registration

#region Controller & API Configuration

const string frontendCorsPolicy = "FrontendCors";
var frontendOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendCorsPolicy, policy =>
    {
        if (frontendOrigins.Length > 0)
        {
            policy.WithOrigins(frontendOrigins)
                  .AllowCredentials();
        }

        policy.AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
    options.Filters.Add(new AuthorizeFilter());
    options.Conventions.Insert(0, new RoutingConfiguration(new Microsoft.AspNetCore.Mvc.RouteAttribute("system-module/api/v2")));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // if (!builder.Environment.IsDevelopment())
    // {
    //     options.AddServer(new OpenApiServer { Url = "/system-module" });
    // }
    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "Edumy SystemManagement API",
        Version = "v2",
        Description = "API quản lý hệ thống cho nền tảng Edumy"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT Bearer token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFiles = new[]
    {
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml",
        "Presentation.Context.xml",
        "Presentation.Models.xml",
    };
    foreach (var xmlFile in xmlFiles)
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath);
    }
});

#endregion Controller & API Configuration

#region Authentication Configuration

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtConfig = builder.Configuration.GetSection("Jwt").Get<JwtConfiguration>();

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtConfig!.Issuer,
        ValidAudience = jwtConfig.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtConfig.SecretKey)),
        ClockSkew = TimeSpan.FromMinutes(jwtConfig.ClockSkewMinutes),
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.NameIdentifier
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken)
                && (path.StartsWithSegments("/system-module/hubs/chat")
                    || path.StartsWithSegments("/system-module/hubs/notification")))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

#endregion Authentication Configuration

#region Authorization Configuration

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

    // Chính sách role cho các endpoint trong hệ thống
    options.AddPolicy(AuthorizePolicies.AdminOnly,
        policy => policy.RequireRole(SystemRole.Admin.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.AdminOrMaintainer,
        policy => policy.RequireRole(
            SystemRole.Admin.ToRoleName(),
            SystemRole.Maintainer.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.InstructorOnly,
        policy => policy.RequireRole(SystemRole.Instructor.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.AdminOrInstructor,
        policy => policy.RequireRole(
            SystemRole.Admin.ToRoleName(),
            SystemRole.Instructor.ToRoleName()));
});

#endregion Authorization Configuration

#region Caching & Context Configuration

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<Presentation.Services.Clients.IAiModuleClient, Presentation.Services.Clients.AiModuleClient>();
builder.Services.AddSingleton(TimeProvider.System);

#endregion Caching & Context Configuration

#region SignalR Configuration

builder.Services.AddSignalR();
builder.Services.AddHostedService<Presentation.SystemManagement.API.Services.NotificationOutboxWorker>();

#endregion SignalR Configuration

#region Job Processing Configuration

builder.Services.AddSingleton<Presentation.Services.Jobs.JobBuffer>();
builder.Services.AddHostedService<Presentation.Services.Jobs.JobConsumerService>();

#endregion Job Processing Configuration

#region Database & Identity Configuration

var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.Services.AddDbContext<Presentation.Context.CoreDBModelContext.ApplicationDbContext>(options =>
{
    // cấu hình sử dụng PostgreSQL với Entity Framework Core và hỗ trợ vector extension
    options.UseNpgsql(connectionString, postgres => postgres.UseVector());
});

builder.Services.AddDataProtection();

builder.Services.AddIdentityCore<Presentation.Models.ApplicationUser>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<Presentation.Context.CoreDBModelContext.ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

#endregion Database & Identity Configuration

#region AutoMapper Configuration

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AutoMapperConfiguration).Assembly);
});

#endregion AutoMapper Configuration

#region Localization Configuration

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

#endregion Localization Configuration

#region Autofac DI Configuration

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
    build.RegisterModule(new CommonModule());
});

#endregion Autofac DI Configuration

var app = builder.Build();

try
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IdentityBootstrapSeeder>()
        .SeedAsync(app.Lifetime.ApplicationStopping);
}
catch (Exception exception)
{
    app.Logger.LogCritical(exception, "Startup role/admin initialization failed; API will not start.");
    throw;
}

#region Middleware Pipeline

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }
app.UseSwagger(options =>
{
    if (!app.Environment.IsDevelopment())
    {
        options.RouteTemplate = "system-module/swagger/{documentName}/swagger.json";
    }
});
app.UseSwaggerUI(options =>
{
    if (app.Environment.IsDevelopment())
    {
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "System API v2");
        options.DocumentTitle = "Edumy System API - Dev";
    }
    else
    {
        options.SwaggerEndpoint("/system-module/swagger/v2/swagger.json", "System API v2");
        options.DocumentTitle = "Edumy System API";
    }
});
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("vi")
    .AddSupportedCultures("vi", "en")
    .AddSupportedUICultures("vi", "en");

app.UseRequestLocalization(localizationOptions);

app.Map("/health", () => Results.Ok(new { status = "healthy", service = "system" })).AllowAnonymous();

app.UseCors(frontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<NotificationHub>("/system-module/hubs/notification");
app.MapHub<ChatHub>("/system-module/hubs/chat", options => options.CloseOnAuthenticationExpiration = true);

#endregion Middleware Pipeline

app.Run();
