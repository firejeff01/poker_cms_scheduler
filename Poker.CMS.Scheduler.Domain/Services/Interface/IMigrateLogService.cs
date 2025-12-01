namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface IMigrateLogService
    {
        Task WriteAsync(DateTime start, DateTime end);
    }
}
