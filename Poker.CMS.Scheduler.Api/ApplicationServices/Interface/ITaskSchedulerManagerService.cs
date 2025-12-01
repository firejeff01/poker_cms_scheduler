using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Interface
{
    public interface ITaskSchedulerManagerService
    {
        Task InitializeAsync();
        Task RegisterOrUpdateJobAsync(ScheduledTask task);
        Task RemoveJobAsync(string taskName);
    }
}
