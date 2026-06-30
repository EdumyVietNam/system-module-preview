using Autofac;
using System.Reflection;

namespace Presentation.Extensions.AutofacDependencies
{
    public class DbContextModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Context"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}
