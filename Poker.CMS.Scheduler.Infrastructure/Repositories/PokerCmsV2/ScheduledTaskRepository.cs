using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2
{
    public class ScheduledTaskRepository : IScheduledTaskRepository
    {
        private readonly CmsDbContext _dbContext;

        public ScheduledTaskRepository(CmsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
      
        public async Task<List<ScheduledTask>> GetEnabledTasksAsync()
        {
            return await _dbContext.scheduled_task.AsNoTracking()
                            .Where(x => x.Status == true)
                            .OrderBy(x => x.Id)
                            .ToListAsync();
        }
    }
}
