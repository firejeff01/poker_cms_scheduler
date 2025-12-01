using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Domain.Services.CardType.Interface
{
    public interface IPloCardHandClassifier
    {
        (Common.Enums.CardType group, string? tag) Classify(int c1, int c2, int c3, int c4);
    }
}
