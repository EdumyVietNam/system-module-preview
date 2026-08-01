using Autofac;
using Presentation.Common.Jobs;
using Presentation.Services.Jobs;
using System.Reflection;

namespace Presentation.Extensions.AutofacDependencies
{
    public class ServicesModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
                .Except<JobProgressTracker>()  
                .Except<JobConsumerService>()
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterType<JobProgressTracker>()
                .As<IJobProgressTracker>()
                .AsSelf()
                .SingleInstance();
        }
    }
}
