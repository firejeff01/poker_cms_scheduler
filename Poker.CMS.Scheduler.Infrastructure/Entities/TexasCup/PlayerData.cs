using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
    public class PlayerData
    {
        [JsonPropertyName("server_id")]
        public CupServerId ServerId { get; set; }

        [JsonPropertyName("cup_id")]
        [Column("cup_id")]
        public int CupRuleId { get; set; }

        [JsonPropertyName("cup_edition")]
        public int CupEdition { get; set; }

        [JsonPropertyName("uid")]
        public long Uid { get; set; }

        [JsonPropertyName("agent_id")]
        public int AgentId { get; set; }

        [JsonPropertyName("account")]
        public string Account { get; set; }

        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        [JsonPropertyName("table_id")]
        public long TableId { get; set; }

        [JsonPropertyName("seat_id")]
        public int SeatId { get; set; }

        [JsonPropertyName("now_bet")]
        public long NowBet { get; set; }

        [JsonPropertyName("win_time")]
        public int WinTime { get; set; }

        [JsonPropertyName("lost_time")]
        public int LostTime { get; set; }

        [JsonPropertyName("buy_time")]
        public int BuyTime { get; set; }

        [JsonPropertyName("buy_gold")]
        public long BuyGold { get; set; }

        [JsonPropertyName("tickets")]
        public int Tickets { get; set; }

        [JsonPropertyName("all_round")]
        public int AllRound { get; set; }

        [JsonPropertyName("rank")]
        public int Rank { get; set; }

        [JsonPropertyName("last_round_start_bet")]
        public long LastRoundStartBet { get; set; }

        [JsonPropertyName("bonus_ratio")]
        public short BonusRatio { get; set; }

        [JsonPropertyName("bonus_gold")]
        public long BonusGold { get; set; }

        [JsonPropertyName("time_bank_sec")]
        public short TimeBankSec { get; set; }

        [JsonPropertyName("create_time")]
        public DateTime CreateTime { get; set; }

        [JsonPropertyName("last_update_time")]
        public DateTime LastUpdateTime { get; set; }

        [JsonPropertyName("del_fl")]
        public int DelFl { get; set; }
    }
}
