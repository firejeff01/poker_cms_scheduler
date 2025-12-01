using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("round_hourly_summary")]
    public class RoundHourlySummary
    {
        [BsonElement("_id")]
        public string Id { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        [BsonElement("uid")]
        public long Uid { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }

        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }

        [BsonElement("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 總牌局數
        /// </summary>
        [BsonElement("round_count")]
        public int RoundCount { get; set; }

        /// <summary>
        /// 總盈利
        /// </summary>
        [BsonElement("total_profit")]
        public long TotalProfit { get; set; }

        /// <summary>
        /// 總虧損
        /// </summary>
        [BsonElement("total_loss")]
        public long TotalLoss { get; set; }

        /// <summary>
        /// 總盈虧 (盈利 - 虧損)
        /// </summary>
        [BsonElement("net_profit")]
        public long NetProfit { get; set; }

        /// <summary>
        /// All-in 總次數
        /// </summary>
        [BsonElement("total_allin_count")]
        public int TotalAllinCount { get; set; }

        /// <summary>
        /// 起手牌 All-in 總次數
        /// </summary>
        [BsonElement("preflop_allin_count")]
        public int PreflopAllinCount { get; set; }

        /// <summary>
        /// 弱牌總次數
        /// </summary>
        [BsonElement("weak_hand_count")]
        public int WeakHandCount { get; set; }

        /// <summary>
        /// 弱牌 All-in 總次數
        /// </summary>
        [BsonElement("weak_hand_allin_count")]
        public int WeakHandAllinCount { get; set; }

        /// <summary>
        /// All-in 總計耗時											
        /// </summary>
        [BsonElement("total_allin_secs")]
        public double TotalAllinSecs { get; set; }

        /// <summary>
        /// 每次押注平均耗時（秒）
        /// </summary>
        [BsonElement("average_bet_secs")]
        public double AverageBetSecs { get; set; }

        /// <summary>
        /// 每次押注時間的誤差平均值（秒）
        /// </summary>
        [BsonElement("average_bet_deviation_secs")]
        public double AverageBetDeviationSecs { get; set; }
    }
}
