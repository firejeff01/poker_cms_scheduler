using System.Globalization;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;

namespace Poker.CMS.Scheduler.Domain.Services.CardType
{
    public class CardHandClassifier : ICardHandClassifier
    {
        private readonly ILongCardHandClassifier _longCard;
        private readonly IShortCardHandClassifier _shortCard;
        private readonly IPloCardHandClassifier _ploCard;

        public CardHandClassifier(
            ILongCardHandClassifier longCard,
            IShortCardHandClassifier shortCard,
            IPloCardHandClassifier ploCard)
        {
            _longCard = longCard;
            _shortCard = shortCard;
            _ploCard = ploCard;
        }

        public bool IsStrongHand(string card, int serverId)
        {
            var cards = getCards(card);

            var (cardType, _) = Classify(cards, serverId);

            return cardType == Common.Enums.CardType.StrongHands;
        }

        private int[] getCards(string card)
        {
            var parts = card.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            int[] cards = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out cards[i]))
                {
                    return Array.Empty<int>();
                }
            }

            return cards;
        }

        private (Common.Enums.CardType group, string? hand) Classify(int[] cards, int serverId)
        {
            if (cards == null || cards.Length == 0)
                return (Common.Enums.CardType.NormalHands, null);

            return serverId switch
            {
                (int)ServerId.NLH or (int)ServerId.AoFNLH when cards.Length >= 2 => _longCard.Classify(cards[0], cards[1]),
                (int)ServerId.SixPlus when cards.Length >= 2 => _shortCard.Classify(cards[0], cards[1]),
                (int)ServerId.PLO or (int)ServerId.AoFPLO when cards.Length >= 4 => _ploCard.Classify(cards[0], cards[1], cards[2], cards[3]),
                _ => (Common.Enums.CardType.NormalHands, null)
            };
        }
    }
}
