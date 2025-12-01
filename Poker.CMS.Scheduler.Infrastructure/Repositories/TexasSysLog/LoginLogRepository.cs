using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSysLog;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSysLog.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSysLog
{
    public class LoginLogRepository: ILoginLogRepository
    {
        private readonly TexasSysLogDbContext _dbContext;

        public LoginLogRepository(TexasSysLogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<LoginLog>> GetListAsync(DateTime start, DateTime end)
        {
            return await _dbContext.login_log
                           .Where(log => log.CreateTime >= start && log.CreateTime < end && log.LoginType == 1)
                           .ToListAsync();
        }
    }
}
