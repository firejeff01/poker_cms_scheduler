using System;
using System.Collections.Generic;
using System.Linq;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;

namespace Poker.CMS.Scheduler.Domain.Services.CardType
{
    public class ShortCardHandClassifier: IShortCardHandClassifier
    {
        private static readonly HashSet<string> Strong = new(StringComparer.OrdinalIgnoreCase)
        {
            "AA",  "KK",  "QQ",  "AKs", "AQs", "JJ",  "TT",  "AKo", "AQo", "KQo",
            "KQs", "JTs", "T9s", "98s", "87s", "87s", "AJs", "KJs"
        };

        private static readonly HashSet<string> Weak = new(StringComparer.OrdinalIgnoreCase)
        {
            "K7o", "A8o", "A9o", "K8o",  "K9o", "Q8o", "Q9o", "J7o", "J8o", "J9o",
            "T7o", "T8o", "T9o", "98o", "87o", "76o", "66",  "77",  "88",  "A7s", 
            "A8s", "A9s", "K8s", "Q8s", "J7s"
        };

        /// <summary>
        /// 判斷牌型, 返回 (group, hand), group 為 1 表示強牌，0 表示弱牌，null 表示不在分類內。hand 為牌型字串。
        /// </summary>
        /// <param name="cardA"></param>
        /// <param name="cardB"></param>
        /// <returns></returns>
        public (Common.Enums.CardType group, string? hand) Classify(int cardA, int cardB)
        {
            if (!IsValidCardNumber(cardA) || !IsValidCardNumber(cardB))
                return (Common.Enums.CardType.NormalHands, null);

            // 取點數（1..13，A=1,2..9,T=10,J=11,Q=12,K=13）
            int r1 = RankOf(cardA);
            int r2 = RankOf(cardB);

            if (r1 == r2)
            {
                string pair = $"{RankChar(r1)}{RankChar(r2)}";
                if (Strong.Contains(pair)) return (Common.Enums.CardType.StrongHands, pair);
                if (Weak.Contains(pair)) return (Common.Enums.CardType.WeakHands, pair);
                return (Common.Enums.CardType.NormalHands, null);
            }

            // 非口袋對：大點數在前（A 當最大）
            int v1 = OrderValue(r1), v2 = OrderValue(r2);
            int hi = v1 >= v2 ? r1 : r2;
            int lo = v1 >= v2 ? r2 : r1;

            string core = $"{RankChar(hi)}{RankChar(lo)}";

            // 不看花色 → 同時檢查 suited / offsuit 兩種
            string suited = core + "s";
            string offsuit = core + "o";

            // 判斷順序：先強再弱；若同時存在 s/o，優先回傳清單裡有的那一種
            if (Strong.Contains(suited)) return (Common.Enums.CardType.StrongHands, suited);
            if (Strong.Contains(offsuit)) return (Common.Enums.CardType.StrongHands, offsuit);
            if (Weak.Contains(suited)) return (Common.Enums.CardType.WeakHands, suited);
            if (Weak.Contains(offsuit)) return (Common.Enums.CardType.WeakHands, offsuit);

            return (Common.Enums.CardType.NormalHands, null);
        }

        private static bool IsValidCardNumber(int v)
        {
            // 合法集合：1..13, 21..33, 41..53, 61..73
            int r = v % 20;                 // 1..13 應成立
            int s = (v - 1) / 20;           // 0,1,2,3
            return r >= 1 && r <= 13 && s >= 0 && s <= 3;
        }

        private static int RankOf(int v) => v % 20; // 1..13

        private static int OrderValue(int r) => r == 1 ? 14 : r; // A 當最大

        private static char RankChar(int r) => r switch
        {
            13 => 'K',
            12 => 'Q',
            11 => 'J',
            10 => 'T',
            1 => 'A',
            _ => (char)('0' + r) // 2..9
        };
    }
}
