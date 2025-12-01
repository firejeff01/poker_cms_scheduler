using Hangfire;
using Poker.CMS.Scheduler.Api.ApplicationServices;
using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;

namespace Poker.CMS.Scheduler.Api.Startup
{
    public class StartupService : IHostedService
    {
        private readonly ITaskSchedulerManagerService _taskServeice;

        public StartupService(ITaskSchedulerManagerService taskServeice)
        {
            _taskServeice = taskServeice;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _taskServeice.InitializeAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
