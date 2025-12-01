using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface IPlayerAiLogService
    {
        Task UpdatePlayerAiLogAsync(DateTime startDateTime, DateTime endDateTime);
    }
}
