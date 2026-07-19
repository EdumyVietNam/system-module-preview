using Autofac;
using System.Reflection;

namespace Presentation.Extensions.AutofacDependencies
{
    public class CommonModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.Load("CommonLibrary"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Common"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}
