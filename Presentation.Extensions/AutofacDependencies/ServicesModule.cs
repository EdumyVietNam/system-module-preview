using Autofac;
using System.Reflection;

namespace Presentation.Extensions.AutofacDependencies
{
    public class ServicesModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}
