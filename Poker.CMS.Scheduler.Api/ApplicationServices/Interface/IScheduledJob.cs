namespace Poker.CMS.Scheduler.Api.ApplicationServices.Interface
{
    public interface IScheduledJob
    {
        Task ExecuteAsync();
    }
}
