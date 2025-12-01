using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Infrastructure.Publishers.Interface
{
    public interface IRiskEventPublisher
    {
        Task PublishAsync();
    }
}
