namespace Poker.CMS.Scheduler.Domain.Services.CardType.Interface
{
    public interface ICardHandClassifier
    {
        bool IsStrongHand(string card, int serverId);
    }
}
