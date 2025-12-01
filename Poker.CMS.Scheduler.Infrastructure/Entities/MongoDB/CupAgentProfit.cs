using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("cup_agent_profit")]
    public sealed class CupAgentProfit
    {
        [BsonId]
        public ObjectId Id { get; set; }
        /// <summary>
        /// 賽事編號
        /// </summary>
        [BsonElement("cup_rule_id")]
        public int CupRuleId { get; set; }
        /// <summary>
        /// 代理商ID
        /// </summary>
        [BsonElement("agent_id")]
        public int AgentId { get; set; }
        /// <summary>
        /// 代理商名稱
        /// </summary>
        [BsonElement("agent_name")]
        public string AgentName { get; set; } = "";
        /// <summary>
        /// 開始時間
        /// </summary>
        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 結束時間
        /// </summary>
        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 比賽狀態
        /// </summary>
        [BsonElement("status")]
        public CupStatus Status { get; set; }
        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; }
        /// <summary>
        /// 賽是類別
        /// </summary>
        [BsonElement("type")]
        public CupType Type { get; set; }
        /// <summary>
        /// 玩法
        /// </summary>
        [BsonElement("server_id")]
        public CupServerId ServerId { get; set; }
        /// <summary>
        /// 每桌人數
        /// </summary>
        [BsonElement("max_seat")]
        public int MaxSeat { get; set; }
        /// <summary>
        /// 破保狀態, true: 破保, false: 未破保
        /// </summary>
        [BsonElement("unbroken_fl")]
        public bool UnbrokenFl { get; set; }
        /// <summary>
        /// 報名費
        /// </summary>
        [BsonElement("register_gold")]
        public long RegisterGold { get; set; }
        /// <summary>
        /// 代理玩家參加人數
        /// </summary>
        [BsonElement("join_ppl")]
        public int JoinPpl { get; set; }
        /// <summary>
        /// 錦標賽總玩家人數
        /// </summary>
        [BsonElement("all_player")]
        public int AllPlayer { get; set; }
        /// <summary>
        /// 代理買入次數
        /// </summary>
        [BsonElement("buy_in_ppl")]
        public int BuyInPpl { get; set; }
        /// <summary>
        /// 總買入次數, 代理總買入金額/報名費
        /// </summary>
        [BsonElement("total_buy_in_ppl")]
        public int TotalBuyInPpl { get; set; }
        /// <summary>
        /// 重複買入次數, (總門票收入-(玩家數*報名費)) / 報名費
        /// </summary>
        [BsonElement("rebuy_in_ppl")]
        public int RebuyInPpl { get; set; }
        /// <summary>
        /// 貢獻度
        /// </summary>
        [BsonElement("contribution")]
        public long Contribution { get; set; } = 0;
        /// <summary>
        /// 錦標賽總買入金額
        /// </summary>
        [BsonElement("total_buy_gold")]
        public long TotalBuyGold { get; set; } = 0;
        /// <summary>
        /// 代理總買入金額
        /// </summary>
        [BsonElement("total_gold")]
        public long TotalGold { get; set; }
        /// <summary>
        /// 代理獎金池獎金
        /// </summary>
        [BsonElement("total_bonus")]
        public long TotalBonus { get; set; } = 0;

        /// <summary>
        /// 獎金池實收
        /// </summary>
        [BsonElement("total_actual_bonus")]
        public long TotalActualBonus { get; set; } = 0;
        /// <summary>
        /// 保底金額
        /// </summary>
        [BsonElement("min_bonus")]
        public long MinBonus { get; set; }
        /// <summary>
        /// 獎金池比例
        /// </summary>
        [BsonElement("prize_pool_rake")]
        public long PrizePoolRake { get; set; } = 0;
        /// <summary>
        /// 代理錦標賽抽水比例
        /// </summary>
        [BsonElement("rake")]
        public long Rake { get; set; } = 0;
        /// <summary>
        /// 盤口費比例
        /// </summary>
        [BsonElement("rake_rake")]
        public long RakeRake { get; set; } = 0;
        /// <summary>
        /// 盤口費
        /// </summary>
        [BsonElement("rake_rake_amount")]
        public long RakeRakeAmount { get; set; } = 0;
        /// <summary>
        /// 促銷費比例
        /// </summary>
        [BsonElement("bonus_rake")]
        public long BonusRake { get; set; } = 0;
        /// <summary>
        /// 促消費金額
        /// </summary>
        [BsonElement("bonus_amount")]
        public long BonusAmount { get; set; } = 0;
        /// <summary>
        /// 服務費
        /// </summary>
        [BsonElement("service_amount")]
        public long ServiceAmount { get; set; } = 0;
        /// <summary>
        /// 可分配獎金
        /// </summary>
        [BsonElement("distributable_bonus")]
        public long DistributableBonus { get; set; } = 0;
        /// <summary>
        /// 報名費總買入金額分配
        /// </summary>
        [BsonElement("allocation_total_purchase_amount")]
        public long AllocationTotalPurchaseAmount { get; set; } = 0;
        /// <summary>
        /// 遊戲商分成比例
        /// </summary>
        [BsonElement("game_gold_split")]
        public long GameGoldSplit { get; set; } = 0;
        /// <summary>
        /// 遊戲商收益
        /// </summary>
        [BsonElement("game_dev_income")]
        public long GameDevIncome { get; set; } = 0;

        /// <summary>
        /// 總代理拆帳比例
        /// </summary>
        [BsonElement("ga_gold_split")]
        public long GaGoldSplit { get; set; } = 0;
        /// <summary>
        /// 代理拆帳比例
        /// </summary>
        [BsonElement("gold_split")]
        public long GoldSplit { get; set; } = 0;

        /// <summary>
        /// 總代理收益
        /// </summary>
        [BsonElement("ga_income")]
        public long GaIncome { get; set; } = 0;

        /// <summary>
        /// 代理支出
        /// </summary>
        [BsonElement("agent_payout")]
        public long AgentPayout { get; set; } = 0;
        /// <summary>
        /// 代理收益
        /// </summary>
        [BsonElement("agent_income")]
        public long AgentIncome { get; set; } = 0;
        /// <summary>
        /// 代理實收
        /// </summary>
        [BsonElement("agent_actual_bonus")]
        public long AgentActualBonus { get; set; } = 0;
        /// <summary>
        /// 遊戲商總收益
        /// </summary>
        [BsonElement("total_game_dev_income")]
        public long TotalGameDevIncome { get; set; } = 0;

    }
}

