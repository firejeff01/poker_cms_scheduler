using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface IPlayerHighProfitService
    {
        Task UpdatePlayerHighProfitAsync(DateTime startDateTime, DateTime endDateTime);
    }
}
