using Autofac;
using Autofac.Extensions.DependencyInjection;
using Presentation.Extensions.AutofacDependencies;
using Presentation.Extensions.AutoMapper;
using Presentation.Extensions.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperConfiguration>());

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new DbContextModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});

var app = builder.Build();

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

app.Run();
