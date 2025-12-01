namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface INotifyService
    {
        Task AlertAsync(Exception ex);
    }
}
