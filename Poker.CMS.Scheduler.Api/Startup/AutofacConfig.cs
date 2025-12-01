using Autofac;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Microsoft.Extensions.Options;
using Poker.CMS.Scheduler.Shared.Settings;
using System.Reflection;
using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Shared.Helpers;
using Poker.CMS.Scheduler.Domain.Services.CardType;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;

namespace Poker.CMS.Scheduler.Api.Startup
{
    /// <summary>
    /// Autofac configuration
    /// </summary>
    public static class AutofacConfig
    {
        public static void ConfigureContainer(ContainerBuilder containerBuilder, IServiceCollection services, Assembly[] assemblies)
        {
            containerBuilder.RegisterAssemblyTypes(assemblies)
                .Where(t => t.Name.EndsWith("Service") ||
                            t.Name.EndsWith("Repository") ||
                            t.Name.EndsWith("FilterDefinition") ||
                            t.Name.EndsWith("Classifier"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            containerBuilder.RegisterAssemblyTypes(assemblies)
                .Where(t => t.Name.EndsWith("Task") || t.Name.EndsWith("Helper"))
                .AsSelf()
                .InstancePerLifetimeScope();

            containerBuilder.RegisterAssemblyTypes(Assembly.Load("Poker.CMS.Scheduler.Api"))
                .Where(t => typeof(IScheduledJob).IsAssignableFrom(t) && !t.IsAbstract)
                .AsSelf()
                .As<IScheduledJob>()
                .InstancePerLifetimeScope();

            containerBuilder.RegisterType<RoundTimeHelper>()
                .AsSelf()
                .InstancePerLifetimeScope();

            // Register DbContext
            containerBuilder.Register(c =>
            {
                var config = c.Resolve<IOptions<ConnectionStrings>>();
                return new CmsDbContext(config.Value.MySQL.CMS_V2);
            }).InstancePerLifetimeScope();

            containerBuilder.Register(c =>
            {
                var config = c.Resolve<IOptions<ConnectionStrings>>();
                return new TexasSysDbContext(config.Value.MySQL.TexasSys);

            }).InstancePerLifetimeScope();
            
            containerBuilder.Register(c =>
            {
                var config = c.Resolve<IOptions<ConnectionStrings>>();
                return new TexasSysLogDbContext(config.Value.MySQL.TexasSysLog);
            }).InstancePerLifetimeScope();

            containerBuilder.Register(c =>
            {
                var config = c.Resolve<IOptions<ConnectionStrings>>();
                return new TexasCupDbContext(config.Value.MySQL.TexasCup);
            }).InstancePerLifetimeScope();

            containerBuilder.Register(c =>
            {
                var config = c.Resolve<IOptions<ConnectionStrings>>();
                return new GameFuntionDbContext(config.Value.MySQL.GameFunction);
            }).InstancePerLifetimeScope();

            // Register MongoDB Repository
            containerBuilder.RegisterType<MongoDbRepository>()
                .As<IMongoDbRepository>()
                .InstancePerLifetimeScope();
        }
    }
}
