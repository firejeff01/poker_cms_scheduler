namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface ISuspiciousPlayerService
    {
        Task UpdatePlayerFeaturesAsync(IEnumerable<long> uids);
    }
}
