using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Scheduler.Infrastructure.Entities.Interface;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB
{
    [CollectionName("round_seat_log")]
    [BsonIgnoreExtraElements]
    public class RoundSeatLog : IDbModel
    {
        #region id

        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("pk")]
        [BsonRepresentation(BsonType.Int64)]
        public long Pk { get; set; }

        /// <summary>
        /// 注單號
        /// </summary>
        [BsonElement("bet_id")]
        [BsonRepresentation(BsonType.Int64)]
        public long BetId { get; set; }

        #endregion id

        [BsonElement("round_start_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime RoundStartTime { get; set; }

        [BsonElement("round_end_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime RoundEndTime { get; set; }

        [BsonElement("account")]
        public string Account { get; set; }

        [BsonElement("AF")]
        public int AF { get; set; }

        /// <summary>
        /// 代理商EV分成比例
        /// </summary>
        [BsonElement("agent_ev_split")]
        [BsonRepresentation(BsonType.Int64)]
        public long AgentEvSplit { get; set; }

        [BsonElement("agent_ev_split_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long AgentEvSplitGold { get; set; }

        [BsonElement("agent_id")]
        public int AgentId { get; set; }

        /// <summary>
        /// 代理商抽水分成比例
        /// </summary>
        [BsonElement("agent_split")]
        [BsonRepresentation(BsonType.Int64)]
        public long AgentSplit { get; set; }

        /// <summary>
        /// 代理商的拆帳總收益(包含EV返現)
        /// </summary>
        [BsonElement("agent_split_all_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long AgentSplitAllGold { get; set; }

        /// <summary>
        /// 代理商抽水
        /// </summary>
        [BsonElement("agent_split_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long AgentSplitGold { get; set; }

        [BsonElement("board_card_0")]
        public string BoardCard0 { get; set; }

        [BsonElement("board_card_1")]
        public string BoardCard1 { get; set; }

        [BsonElement("board_card_2")]
        public string BoardCard2 { get; set; }

        [BsonElement("buy_ev_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long BuyEvGold { get; set; }

        [BsonElement("card")]
        public string Card { get; set; }

        [BsonElement("client_uid")]
        [BsonRepresentation(BsonType.Int64)]
        public long ClientUid { get; set; }

        [BsonElement("company_name")]
        public string CompanyName { get; set; }

        [BsonElement("contribution")]
        [BsonRepresentation(BsonType.Int64)]
        public long Contribution { get; set; }

        [BsonElement("contribution_ratio")]
        [BsonRepresentation(BsonType.Int64)]
        public long ContributionRatio { get; set; }

        [BsonElement("ev_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long EvGold { get; set; }

        /// <summary>
        /// EV盈虧 (已經跟總代分成過的)
        /// </summary>
        [BsonElement("ev_revenue_split")]
        [BsonRepresentation(BsonType.Int64)]
        public long EvRevenueSplit { get; set; }

        [BsonElement("ga_ev_split_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long GaEvSplitGold { get; set; }

        [BsonElement("ga_id")]
        public int GaId { get; set; }

        [BsonElement("game_nickname")]
        public string GameNickname { get; set; }

        [BsonElement("ga_split_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long GaSplitGold { get; set; }

        [BsonElement("gold_add")]
        [BsonRepresentation(BsonType.Int64)]
        public long GoldAdd { get; set; }

        [BsonElement("gold_new")]
        [BsonRepresentation(BsonType.Int64)]
        public long GoldNew { get; set; }

        [BsonElement("gold_old")]
        [BsonRepresentation(BsonType.Int64)]
        public long GoldOld { get; set; }

        [BsonElement("gold_type")]
        public int GoldType { get; set; }

        [BsonElement("ip")]
        public string Ip { get; set; }

        [BsonElement("nickname")]
        public string Nickname { get; set; }

        [BsonElement("pots_all_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long PotsAllGold { get; set; }

        [BsonElement("rake")]
        [BsonRepresentation(BsonType.Int64)]
        public long Rake { get; set; }

        [BsonElement("rake_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long RakeGold { get; set; }

        /// <summary>
        /// 抽水 (已經跟總代分成過的)
        /// </summary>
        [BsonElement("rake_gold_split")]
        [BsonRepresentation(BsonType.Int64)]
        public long RakeGoldSplit { get; set; }

        [BsonElement("round_id")]
        public string RoundId { get; set; }

        [BsonElement("round_rake_gold")]
        [BsonRepresentation(BsonType.Int64)]
        public long RoundRakeGold { get; set; }

        [BsonElement("seat_id")]
        public int SeatId { get; set; }

        [BsonElement("sea_type")]
        public int SeaType { get; set; }

        [BsonElement("server_id")]
        public int ServerId { get; set; }

        [BsonElement("table_id")]
        public int TableId { get; set; }

        [BsonElement("table_type")]
        public int TableType { get; set; }

        [BsonElement("uid")]
        [BsonRepresentation(BsonType.Int64)]
        public long Uid { get; set; }

        [BsonElement("max_card_0")]
        public string MaxCard0 { get; set; }

        [BsonElement("max_card_1")]
        public string MaxCard1 { get; set; }

        [BsonElement("max_card_2")]
        public string MaxCard2 { get; set; }

        [BsonElement("max_card_type")]
        public short MaxCardType { get; set; }

        [BsonElement("preflop_allin")]
        public int PreflopAllin { get; set; }

        [BsonElement("allin_secs")]
        public int AllinSecs { get; set; }

        [BsonElement("average_bet_seconds")]
        public int AverageBetSeconds { get; set; }

        [BsonElement("average_bet_deviation_seconds")]
        public int AverageBetDeviationSeconds { get; set; }
    }
}
