using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("cup_player_profit")]
    public sealed class CupPlayerProfit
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
        /// 玩家ID
        /// </summary>
        [BsonElement("uid")]
        public long Uid { get; set; }
        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        [BsonElement("account")]
        public string Account { get; set; }
        /// <summary>
        /// 暱稱
        /// </summary>
        [BsonElement("nickname")]
        public string Nickname { get; set; }
        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; }
        /// <summary>
        /// 賽事類別
        /// </summary>
        [BsonElement("type")]
        public CupType Type { get; set; }
        /// <summary>
        /// 玩法
        /// </summary>
        [BsonElement("server_id")]
        public CupServerId ServerId { get; set; }
        /// <summary>
        /// 錦標賽開始時間
        /// </summary>
        [BsonElement("start_time")]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 錦標賽結束時間
        /// </summary>
        [BsonElement("end_time")]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 每桌人數
        /// </summary>
        [BsonElement("max_seat")]
        public int MaxSeat { get; set; }
        /// <summary>
        /// 保底
        /// </summary>
        [BsonElement("min_bonus")]
        public long MinBonus { get; set; }
        /// <summary>
        /// 買入(報名費)
        /// </summary>
        [BsonElement("register_gold")]
        public long RegisterGold { get; set; }
        /// <summary>
        /// 門票
        /// </summary>
        [BsonElement("ticket")]
        public int Ticket { get; set; }

        /// <summary>
        /// 買入次數
        /// </summary>
        [BsonElement("buy_time")]
        public int BuyTime { get; set; }
        /// <summary>
        /// 門票張數
        /// </summary>
        [BsonElement("ticket_num")]
        public int TicketNum { get; set; }
        /// <summary>
        /// 總買入(報名費)
        /// </summary>
        [BsonElement("buy_gold")]
        public long BuyGold { get; set; }
        /// <summary>
        /// 手牌數
        /// </summary>
        [BsonElement("all_round")]
        public int AllRound { get; set; }
        /// <summary>
        /// 獎金
        /// </summary>
        [BsonElement("bonus_gold")]
        public long BonusGold { get; set; }
        /// <summary>
        /// 盈虧
        /// </summary>
        [BsonElement("player_profit")]
        public long PlayerProfit { get; set; }
    }
}

