namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface IOneWayHandicapService
    {
        Task<IEnumerable<long>> UpdateOneWayHandicapAsync();
    }
}
