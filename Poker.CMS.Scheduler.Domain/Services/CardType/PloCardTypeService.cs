using System;
using System.Collections.Generic;
using System.Linq;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Domain.Services.CardType.Interface;

namespace Poker.CMS.Scheduler.Domain.Services.CardType
{
    /// <summary>
    /// Pot-Limit Omaha 四張手牌強弱分類（看花色）
    /// 強牌：AA + {KQ,QJ,JT,T9,98,KJ,QT} 且 double-suited（兩種花色各兩張）
    /// 弱牌：R1~R4（見下方註解）
    /// </summary>
    public class PloCardHandClassifier : IPloCardHandClassifier
    {
        // 允許當作強牌踢腳的「點數組」（不含 A；順序無關）
        // A=1, T=10, J=11, Q=12, K=13
        private static readonly (int hi, int lo)[] StrongAATemplates = new[]
        {
            (13, 12), // KQ
            (12, 11), // QJ
            (11, 10), // JT
            (10,  9), // T9
            ( 9,  8), // 98
            (13, 11), // KJ
            (12, 10), // QT
        };

        public (Common.Enums.CardType group, string? tag) Classify(int c1, int c2, int c3, int c4)
        {
            var cards = new[] { c1, c2, c3, c4 };
            if (!cards.All(IsValidCard)) return (Common.Enums.CardType.NormalHands, null);

            var ranks = cards.Select(RankOf).ToArray(); // 1..13
            var suits = cards.Select(SuitOf).ToArray(); // 0..3

            // ---------- 強牌（AA + 指定踢腳 + double-suited） ----------
            if (IsStrongAAWithKickersDoubleSuited(ranks, suits, out var strongTag))
                return (Common.Enums.CardType.StrongHands, strongTag);

            // ---------- 弱牌 ----------
            // R1：四張皆不同點數、完全不相連（含 A-K / A-2 視為相連）、且四色皆不同（彩虹）
            if (AllDistinct(ranks) && !AnyConnected(ranks) && IsRainbow(suits))
                return (Common.Enums.CardType.WeakHands, "Weak:R1");

            // R2：三條或鐵支
            if (HasTripsOrQuads(ranks))
                return (Common.Enums.CardType.WeakHands, "Weak:R2");

            // R3：單對且 <= J；另外兩張彼此不同花、彼此不相連、且都 < J
            if (IsWeakRuleR3(ranks, suits))
                return (Common.Enums.CardType.WeakHands, "Weak:R3");

            // R4：單張 A，其餘三張 ≤ 9 且三者互不相連
            if (IsWeakRuleR4(ranks))
                return (Common.Enums.CardType.WeakHands, "Weak:R4");

            return (Common.Enums.CardType.NormalHands, null);
        }

        private static bool IsStrongAAWithKickersDoubleSuited(int[] ranks, int[] suits, out string tag)
        {
            tag = "";

            // 必須正好兩張 A
            if (ranks.Count(r => r == 1) != 2) return false;

            // 踢腳點數（去掉 A 的兩張）
            var kickers = ranks.Where(r => r != 1).OrderByDescending(NormalRankOrder).ToArray();
            if (kickers.Length != 2) return false;

            var pair = (hi: Math.Max(kickers[0], kickers[1]),
                        lo: Math.Min(kickers[0], kickers[1]));

            // 是否在允許的 AA 模式清單中
            if (!StrongAATemplates.Contains(pair)) return false;

            // double-suited：四張牌剛好只有兩種花色，且各出現兩張
            if (!IsDoubleSuited(suits)) return false;

            tag = $"Strong:AA-{RankChar(pair.hi)}{RankChar(pair.lo)}(dbl)";
            return true;
        }

        private static bool IsWeakRuleR3(int[] ranks, int[] suits)
        {
            var groups = ranks.GroupBy(r => r).OrderByDescending(g => g.Count()).ToList();
            if (groups.Count != 3) return false;            // 單對 + 兩張單牌 → 3 組
            var pair = groups.First();
            if (pair.Count() != 2) return false;

            // 對子 <= J（A 不算 <= J）
            var pairRank = pair.Key;
            if (pairRank > 11 && pairRank != 1) return false;

            // 兩張單牌
            var singleIdx = Enumerable.Range(0, ranks.Length).Where(i => ranks[i] != pairRank).ToArray();
            if (singleIdx.Length != 2) return false;

            int rA = ranks[singleIdx[0]], rB = ranks[singleIdx[1]];
            int sA = suits[singleIdx[0]], sB = suits[singleIdx[1]];

            // 單牌彼此不同花、彼此不相連、且皆 < J
            if (sA == sB) return false;
            if (IsAdjacent(rA, rB)) return false;
            if (!(rA < 11 && rB < 11)) return false;

            return true;
        }

        private static bool IsWeakRuleR4(int[] ranks)
        {
            // 單張 A
            if (ranks.Count(r => r == 1) != 1) return false;

            var others = ranks.Where(r => r != 1).ToArray();
            if (others.Any(r => r > 9)) return false; // 其餘三張 ≤ 9

            // 三者互不相連（A-2 也算相連，但此規則只檢查三張之間）
            for (int i = 0; i < others.Length; i++)
                for (int j = i + 1; j < others.Length; j++)
                    if (IsAdjacent(others[i], others[j])) return false;

            return true;
        }

        private static bool IsValidCard(int v)
        {
            // 合法：1..13, 21..33, 41..53, 61..73
            int r = v % 20;      // 1..13
            int s = (v - 1) / 20; // 0..3
            return r >= 1 && r <= 13 && s >= 0 && s <= 3;
        }

        private static int RankOf(int v) => v % 20;       // 1..13 (A=1)
        private static int SuitOf(int v) => (v - 1) / 20; // 0..3

        private static bool AllDistinct(int[] ranks) => ranks.Distinct().Count() == 4;

        private static bool AnyConnected(int[] ranks)
        {
            for (int i = 0; i < ranks.Length; i++)
                for (int j = i + 1; j < ranks.Length; j++)
                    if (IsAdjacent(ranks[i], ranks[j])) return true;
            return false;
        }

        private static bool IsAdjacent(int r1, int r2)
        {
            // A 作高（K-A 相連），另視 A-2 為相連
            int h1 = r1 == 1 ? 14 : r1;
            int h2 = r2 == 1 ? 14 : r2;
            if (Math.Abs(h1 - h2) == 1) return true; // 包含 K-A
            return (r1 == 1 && r2 == 2) || (r1 == 2 && r2 == 1); // A-2
        }

        private static bool IsRainbow(int[] suits) => suits.Distinct().Count() == 4;

        private static bool IsDoubleSuited(int[] suits)
        {
            var counts = suits.GroupBy(s => s).Select(g => g.Count()).OrderByDescending(x => x).ToArray();
            return counts.Length == 2 && counts[0] == 2 && counts[1] == 2;
        }

        private static int NormalRankOrder(int r) => r == 1 ? 14 : r;

        private static char RankChar(int r) => r switch
        {
            13 => 'K',
            12 => 'Q',
            11 => 'J',
            10 => 'T',
            1 => 'A',
            _ => (char)('0' + r) // 2..9
        };

        // 三條或鐵支（任一點數出現次數 >= 3）
        private static bool HasTripsOrQuads(int[] ranks)
        {
            // ranks 例如 [1,1,1,9] / [7,7,7,7] / …
            return ranks.GroupBy(r => r).Any(g => g.Count() >= 3);
        }
    }
}
