using System.Reflection;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Hangfire;
using Hangfire.Mongo;
using Hangfire.Mongo.Migration.Strategies;
using Hangfire.Mongo.Migration.Strategies.Backup;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.SignalR;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Web;
using Poker.CMS.Common.Interface;
using Poker.CMS.Common.Json;
using Poker.CMS.Common.Logging;
using Poker.CMS.Common.Middlewares;
using Poker.CMS.Common.Repository;
using Poker.CMS.Scheduler.Api.Exceptions;
using Poker.CMS.Scheduler.Api.Exceptions.Interface;
using Poker.CMS.Scheduler.Api.Filters;
using Poker.CMS.Scheduler.Api.Middlewares;
using Poker.CMS.Scheduler.Api.Startup;
using Poker.CMS.Scheduler.Domain.Services;
using Poker.CMS.Scheduler.Domain.Services.CardType;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition; // 你剛新增的 PassThroughRoundSeatLogFilter 所在命名空間
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;
using Poker.CMS.Scheduler.Infrastructure.IndexDefinitions.Interface;
using Poker.CMS.Scheduler.Infrastructure.Publishers;
using Poker.CMS.Scheduler.Infrastructure.Publishers.Interface;
using Poker.CMS.Scheduler.Shared.Settings;
using FilterDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter;
using InfrastructureDto = Poker.CMS.Scheduler.Infrastructure.DTO;


try
{
    var builder = WebApplication.CreateBuilder(args);

    #region Logging
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
    builder.Host.UseNLog();
    GlobalConfiguration.Configuration.UseNLogLogProvider();
    #endregion

    #region Configuration
    var env = builder.Environment.EnvironmentName;
    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true);
    #endregion

    builder.Services.Configure<AppSettings>(builder.Configuration);
    builder.Services.Configure<ConnectionStrings>(
        builder.Configuration.GetSection("ConnectionStrings"));

    #region Kestrel Timeout
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(10);
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(10);
    });
    #endregion

    #region DataProtection
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(@"/app/data-protection-keys"))
        .SetApplicationName("Poker.CMS.Scheduler.Api");
    #endregion

    #region MongoDB & Hangfire
    var settings = builder.Configuration.Get<AppSettings>();
    if (settings.Hangfire.StartServer)
    {
        var migrationOptions = new MongoMigrationOptions
        {
            MigrationStrategy = new DropMongoMigrationStrategy(),
            BackupStrategy = new CollectionMongoBackupStrategy()
        };

        builder.Services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                  .UseSimpleAssemblyNameTypeSerializer()
                  .UseRecommendedSerializerSettings()
                  .UseMongoStorage(settings.ConnectionStrings.MongoDB.PokerCMSHangfire, new MongoStorageOptions
                  {
                      MigrationOptions = migrationOptions,
                      CheckConnection = false,
                      CheckQueuedJobsStrategy = CheckQueuedJobsStrategy.Poll,
                      Prefix = "Scheduler"
                  })
                  .UseFilter(new AutomaticRetryAttribute { Attempts = 0 });
        });

        builder.Services.AddHangfireServer(options =>
        {
            options.Queues = new[] { "default", "schedule" };
        });
    }
    #endregion

    #region DI & Autofac
    builder.Services.AddSingleton<RiskEventPublisher>();
    builder.Services.AddHttpClient<IRiskEventPublisher, RiskEventPublisher>();

    builder.Services.AddTransient<LoggingHandler>();
    builder.Services.AddHttpClient("LogHttpClient")
    .AddHttpMessageHandler<LoggingHandler>();

    builder.Services.AddScoped<IExceptionHandler, ExceptionHandler>();
    builder.Services.AddSingleton<INotifier, AssistantApiRepository>();
    builder.Services.AddHttpClient<AssistantApiRepository>("LogHttpClient", (sp, client) =>
    {
        client.BaseAddress = new Uri(settings.Urls.Assistant);
    });
    builder.Services.AddScoped<INotifyService, NotifyService>();

    // 移除錯誤的 InfrastructureDto 用法，直接使用 FilterDto
    builder.Services.AddScoped<IMongoFilterDefinition<RoundSeatLog, FilterDto>, RoundSeatLogFilter>();
    // Register  FilterDefinition
    builder.Services.AddScoped<IMongoFilterDefinition<RoundHourlySummary, InfrastructureDto.RoundHourlySummary.Filter>, RoundHourlySummaryFilter>();
    builder.Services.AddScoped<IMongoFilterDefinition<RoundDailySummary, InfrastructureDto.RoundDailySummary.Filter>, RoundDailySummaryFilter>();
    builder.Services.AddScoped<IMongoFilterDefinition<PlayerAttributeLog, InfrastructureDto.PlayerAttributeLog.Filter>, PlayerAttributeLogFilter>();

    var assemblies = new[]
    {
        Assembly.Load("Poker.CMS.Scheduler.Api"),
        Assembly.Load("Poker.CMS.Scheduler.Domain"),
        Assembly.Load("Poker.CMS.Scheduler.Infrastructure"),
    };

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
    builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterType<ExceptionHandler>().As<IExceptionHandler>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<NotifyService>().As<INotifyService>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<AssistantApiRepository>().As<INotifier>().SingleInstance();
        containerBuilder.RegisterType<LoggingHandler>();

        AutofacConfig.ConfigureContainer(containerBuilder, builder.Services, assemblies);

        containerBuilder.RegisterType<StartupService>()
        .As<IHostedService>()
        .SingleInstance();
    });

    builder.Services.AddSingleton<ILongCardHandClassifier, LongCardHandClassifier>();
    builder.Services.AddSingleton<IPloCardHandClassifier, PloCardHandClassifier>();
    builder.Services.AddSingleton<IShortCardHandClassifier, ShortCardHandClassifier>();

    #endregion

    #region Controllers & JSON
    builder.Services.AddControllers().AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy = new SnakeCaseNamingPolicy();
        opts.JsonSerializerOptions.DictionaryKeyPolicy = new SnakeCaseNamingPolicy();
    });
    builder.Services.AddHttpContextAccessor();
    #endregion

    #region Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("scheduler", new OpenApiInfo { Title = "Scheduler", Version = "v1" });
    });
    #endregion


    var app = builder.Build();

    #region Middleware
    var forwardedHeadersOptions = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    };
    forwardedHeadersOptions.KnownNetworks.Clear();
    forwardedHeadersOptions.KnownProxies.Clear();
    app.UseForwardedHeaders(forwardedHeadersOptions);

    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseRequestLogging();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    #endregion

    #region Hangfire Dashboard & Global Filters
    if (settings?.Hangfire.StartServer == true)
    {
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[]
            {
                new HangfireDashboardAuthFilter(new BasicAuthAuthorizationFilterOptions
                {
                    RequireSsl = false,
                    SslRedirect = false,
                    LoginCaseSensitive = true,
                    Users = new[]
                    {
                        new BasicAuthAuthorizationUser
                        {
                            Login = settings.Hangfire.Account,
                            PasswordClear = settings.Hangfire.Password
                        }
                    }
                })
            }
        });

        var exceptionHandler = app.Services.GetRequiredService<IExceptionHandler>();
        var jobLogger = app.Services.GetRequiredService<ILogger<JobExceptionHandlingFilter>>();
        GlobalJobFilters.Filters.Add(new JobExceptionHandlingFilter(exceptionHandler, jobLogger));
    }
    #endregion



#if DEBUG
    app.UseDeveloperExceptionPage();
#endif

    #region Swagger UI
    if (settings?.IsDevelopment == true)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/scheduler/swagger.json", "Scheduler");
            c.RoutePrefix = "swagger";
        });
    }

    app.UseHttpsRedirection();
    app.MapControllers();
    #endregion

    #region Version endpoint
    app.MapGet("/version", () =>
    {
        var version = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;
        return Results.Ok(new { version });
    });
    #endregion

    #region Initialize MongoDB Indexes
    async Task InitializeMongoIndexesAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        var indexDefinitions = serviceProvider.GetServices<IMongoIndexDefinition>();
        var notifier = serviceProvider.GetRequiredService<INotifier>();
        var indexManager = new MongoIndexManager(indexDefinitions, notifier);

        await indexManager.EnsureAllIndexesAsync();
    }

    await InitializeMongoIndexesAsync(app.Services);
    #endregion

    app.Run();
}
catch (Exception ex)
{
    var logger = NLog.LogManager.GetCurrentClassLogger();
    logger.Error(ex, "Application stopped due to exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
