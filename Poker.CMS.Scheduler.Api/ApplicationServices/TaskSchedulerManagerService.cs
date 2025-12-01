using Hangfire;
using Hangfire.Storage;
using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices
{
    public class TaskSchedulerManagerService : ITaskSchedulerManagerService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IScheduledTaskRepository _taskRepo;
        private readonly ILogger<TaskSchedulerManagerService> _logger;
        private readonly TimeZoneInfo _timeZone;
        private const string _refreshScheduledTaskName = "RefreshScheduledTasks";
        private const string _scheduleQueueName = "schedule";

        public TaskSchedulerManagerService(
            IServiceProvider serviceProvider,
            IScheduledTaskRepository taskRepo,
            IConfiguration config,
            ILogger<TaskSchedulerManagerService> logger)
        {
            _serviceProvider = serviceProvider;
            _taskRepo = taskRepo;
            _logger = logger;
            var timeZoneId = config.GetValue<string>("Hangfire:Timezone") ?? "Asia/Taipei";
            _timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }

        public async Task InitializeAsync()
        {
            var tasks = await _taskRepo.GetEnabledTasksAsync();

            foreach (var task in tasks)
            {
                await RegisterOrUpdateJobAsync(task);
            }

            // 註冊定期重新整理任務
            RecurringJob.AddOrUpdate(
                _refreshScheduledTaskName,
                queue: _scheduleQueueName,
                () => RefreshJobsAsync(),
                "*/5 * * * *",
                new RecurringJobOptions { TimeZone = _timeZone });
        }


        public Task RegisterOrUpdateJobAsync(ScheduledTask task)
        {
            try
            {
                var typeName = $"Poker.CMS.Scheduler.Api.ApplicationServices.Jobs.{task.TaskName}";
                var type = Type.GetType(typeName);

                if (type == null)
                {
                    _logger.LogError($"無法找到類別: {typeName}");
                    return Task.CompletedTask;
                }

                var job = (IScheduledJob)_serviceProvider.GetRequiredService(type);

                RecurringJob.AddOrUpdate(
                    task.TaskName,
                    queue: _scheduleQueueName,
                    () => job.ExecuteAsync(),
                    task.CronExpression,
                    new RecurringJobOptions { TimeZone = _timeZone });

                _logger.LogInformation($"Registered task {task.TaskName} with cron {task.CronExpression}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to register task {task.TaskName}");
            }

            return Task.CompletedTask;
        }



        public Task RemoveJobAsync(string taskName)
        {
            RecurringJob.RemoveIfExists(taskName);
            return Task.CompletedTask;
        }

        public async Task RefreshJobsAsync()
        {
            var tasks = await _taskRepo.GetEnabledTasksAsync();

            var existingJobs = JobStorage.Current.GetConnection().GetRecurringJobs();

            var existingJobIds = existingJobs.Select(j => j.Id).ToHashSet();

            var protectedJobs = new HashSet<string>
            {
                _refreshScheduledTaskName
            };

            foreach (var task in tasks)
            {
                await RegisterOrUpdateJobAsync(task);
            }

            foreach (var jobId in existingJobIds.Except(tasks.Select(t => t.TaskName)))
            {
                if (protectedJobs.Contains(jobId))
                    continue;

                RecurringJob.RemoveIfExists(jobId);
                _logger.LogInformation($"Removed job {jobId}");
            }
        }

    }
}
