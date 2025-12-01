namespace Poker.CMS.Scheduler.Domain.Services.CardType.Interface
{
    public interface ICardHandService
    {
        bool IsStrongHand(string card, int serverId);
    }
}
