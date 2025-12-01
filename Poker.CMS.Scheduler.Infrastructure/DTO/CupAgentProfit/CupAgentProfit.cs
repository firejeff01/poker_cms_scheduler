using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.DTO.CupAgentProfit
{
    public sealed class CupAgentProfit
    {
        /// <summary>
        /// 賽事編號
        /// </summary>
        public int CupRuleId { get; set; }
        /// <summary>
        /// 代理商ID
        /// </summary>
        public int AgentId { get; set; }
        /// <summary>
        /// 代理商名稱
        /// </summary>
        public string AgentName { get; set; } = "";
        /// <summary>
        /// 開始時間
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 結束時間
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 比賽狀態
        /// </summary>
        public CupStatus Status { get; set; }
        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 賽是類別
        /// </summary>
        public CupType Type { get; set; }
        /// <summary>
        /// 玩法
        /// </summary>
        public CupServerId ServerId { get; set; }
        /// <summary>
        /// 每桌人數
        /// </summary>
        public int MaxSeat { get; set; }

        /// <summary>
        /// 破保flag, true: 破保, false: 未破保
        /// </summary>
        public bool UnbrokenFl { get; set; }

        /// <summary>
        /// 報名費
        /// </summary>
        public long RegisterGold { get; set; }
        /// <summary>
        /// 代理玩家參加人數
        /// </summary>
        public int JoinPpl { get; set; }
        /// <summary>
        /// 錦標賽總玩家人數
        /// </summary>
        public int AllPlayer { get; set; }
        /// <summary>
        /// 代理買入次數
        /// </summary>
        public int BuyInPpl { get; set; }
        /// <summary>
        /// 總買入次數, 代理總買入金額/報名費
        /// </summary>
        public int TotalBuyInPpl { get; set; }
        /// <summary>
        /// 重複買入次數, (總門票收入-(玩家數*報名費)) / 報名費
        /// </summary>
        public int RebuyInPpl { get; set; }
        /// <summary>
        /// 貢獻度
        /// </summary>
        public long Contribution { get; set; } = 0;
        /// <summary>
        /// 錦標賽總買入金額
        /// </summary>
        public long TotalBuyGold { get; set; } = 0;
        /// <summary>
        /// 代理總買入金額
        /// </summary>
        public long TotalGold { get; set; }
        /// <summary>
        /// 代理獎金池獎金
        /// </summary>
        public long TotalBonus { get; set; } = 0;
        public long TotalActualBonus { get; set; } = 0;
        /// <summary>
        /// 保底金額
        /// </summary>
        public long MinBonus { get; set; }
        /// <summary>
        /// 獎金池比例
        /// </summary>
        public long PrizePoolRake { get; set; } = 0;
        /// <summary>
        /// 代理錦標賽抽水比例
        /// </summary>
        public long Rake { get; set; } = 0;
        /// <summary>
        /// 盤口費比例
        /// </summary>
        public long RakeRake { get; set; } = 0;

        /// <summary>
        /// 盤口費
        /// </summary>
        public long RakeRakeAmount { get; set; } = 0;

        /// <summary>
        /// 促銷費比例
        /// </summary>
        public long BonusRake { get; set; } = 0;
        /// <summary>
        /// 促消費金額
        /// </summary>
        public long BonusAmount { get; set; } = 0;
        /// <summary>
        /// 服務費
        /// </summary>
        public long ServiceAmount { get; set; } = 0;
        /// <summary>
        /// 可分配獎金
        /// </summary>
        public long DistributableBonus { get; set; } = 0;
        /// <summary>
        /// 報名費總買入金額分配
        /// </summary>
        public long AllocationTotalPurchaseAmount { get; set; } = 0;
        /// <summary>
        /// 遊戲商拆帳比例
        /// </summary>
        public long GameGoldSplit { get; set; } = 0;
        /// <summary>
        /// 遊戲商收益
        /// </summary>
        public long GameDevIncome { get; set; } = 0;
        /// <summary>
        /// 總代理拆帳比例
        /// </summary>
        public long GaGoldSplit { get; set; } = 0;
        /// <summary>
        /// 代理拆帳比例
        /// </summary>
        public long GoldSplit { get; set; } = 0;
        /// <summary>
        /// 總代理收益
        /// </summary>
        public long GaInCome { get; set; } = 0;
        /// <summary>
        /// 代理支出
        /// </summary>
        public long AgentPayout { get; set; } = 0;
        /// <summary>
        /// 代理收益
        /// </summary>
        public long AgentIncome { get; set; } = 0;
        /// <summary>
        /// 代理實收
        /// </summary>
        public long AgentActualBonus { get; set; } = 0;
        /// <summary>
        /// 遊戲商總收益
        /// </summary>
        public long TotalGameDevIncome { get; set; } = 0;
    }
}

