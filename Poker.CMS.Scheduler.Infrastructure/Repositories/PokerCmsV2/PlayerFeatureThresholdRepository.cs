using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2
{
    public class PlayerFeatureThresholdRepository : IPlayerFeatureThresholdRepository
    {

        private readonly CmsDbContext _dbContext;

        public PlayerFeatureThresholdRepository(CmsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PlayerFeatureThreshold>> GetAllAsync()
        {
            return _dbContext.player_feature_threshold.AsNoTracking().ToList();
        }
    }
}
