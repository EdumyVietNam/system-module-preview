#region Using

using Autofac;
using Autofac.Extensions.DependencyInjection;
using Presentation.Extensions.AutofacDependencies;
using Presentation.Extensions.AutoMapper;
using Presentation.Extensions.Middlewares;

#endregion Using

var builder = WebApplication.CreateBuilder(args);

#region Controller & API Configuration

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion Controller & API Configuration

#region Caching & Context Configuration

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

#endregion Caching & Context Configuration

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
    build.RegisterModule(new DbContextModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});

#endregion Autofac DI Configuration

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("vi")
    .AddSupportedCultures("vi", "en")
    .AddSupportedUICultures("vi", "en");

app.UseRequestLocalization(localizationOptions);

app.UseAuthorization();

app.MapControllers();

#endregion Middleware Pipeline

app.Run();
