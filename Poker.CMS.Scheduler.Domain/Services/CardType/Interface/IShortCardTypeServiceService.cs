using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Domain.Services.CardType.Interface
{
    public interface IShortCardHandClassifier
    {
        (Common.Enums.CardType group, string? hand) Classify(int cardA, int cardB);
    }
}
