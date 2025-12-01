using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IPlayerAttributeLogRepository
    {
        Task<IEnumerable<PlayerAttributeLog>> GetByFilterAsync(Filter filter);
        Task BulkWriteAsync(IEnumerable<WriteModel<PlayerAttributeLog>> bulkOps);
        Task<Dictionary<long, PlayerAttributeLog>> GetPlayerAttrDictAsync(Filter filter);
    }
}
