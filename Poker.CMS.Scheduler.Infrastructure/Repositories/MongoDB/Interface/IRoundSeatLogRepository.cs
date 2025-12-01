using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using FilterDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter;
using PlayerHighProfitFilterDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit.Filter;
using PlayerHighProfitDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit.PlayerHighProfit;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface
{
    public interface IRoundSeatLogRepository
    {
        Task<IEnumerable<RoundSeatLog>> GetByFilterAsync(FilterDto filter);
        Task<IEnumerable<PlayerHighProfitDto>> GetPlayerHighProfitAsync(PlayerHighProfitFilterDto filter);
    }
}
