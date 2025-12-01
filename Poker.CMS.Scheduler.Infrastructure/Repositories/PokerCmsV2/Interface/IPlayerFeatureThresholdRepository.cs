using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface
{
    public interface IPlayerFeatureThresholdRepository
    {
        Task<List<PlayerFeatureThreshold>> GetAllAsync();
    }
}
