using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2
{
    public class RiskEventRepository : IRiskEventRepository
    {

        private readonly CmsDbContext _dbContext;

        public RiskEventRepository(CmsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task InsertAsync(List<RiskEvent> riskEvents)
        {
            _dbContext.risk_event.AddRange(riskEvents);
            await _dbContext.SaveChangesAsync();
        }

    }
}
