using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSysLog;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSysLog.Interface
{
    public interface ILoginLogRepository
    {
        Task<IEnumerable<LoginLog>> GetListAsync(DateTime start, DateTime end);
    }
}
