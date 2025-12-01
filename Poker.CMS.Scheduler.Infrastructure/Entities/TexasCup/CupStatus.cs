using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
	public class CupStatus
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("server_id")]
		public CupServerId ServerId { get; set; }

		[JsonPropertyName("agent_id")]
		public string AgentId { get; set; }

		[JsonPropertyName("status")]
		public Common.Enums.CupStatus Status { get; set; }

		[JsonPropertyName("stage")]
		public CupStage Stage { get; set; }

		[JsonPropertyName("cup_edition")]
		public int CupEdition { get; set; }

		[JsonPropertyName("event_time")]
		public DateTime EventTime { get; set; }

		[JsonPropertyName("end_time")]
		public DateTime EndTime { get; set; }

		[JsonPropertyName("blind_lv")]
		public int BlindLv { get; set; }

		[JsonPropertyName("next_lv_up_sec")]
		public int NextLvUpSec { get; set; }

		[JsonPropertyName("all_player")]
		public int AllPlayer { get; set; }

		[JsonPropertyName("remaining_player")]
		public int RemainingPlayer { get; set; }

		[JsonPropertyName("buy_in_ppl")]
		public int BuyInPpl { get; set; }

		[JsonPropertyName("rebuy_in_ppl")]
		public int RebuyInPpl { get; set; }

		[JsonPropertyName("ticket_in_ppl")]
		public int TicketInPpl { get; set; }

		[JsonPropertyName("total_ticket_gold")]
		public long TotalTicketGold { get; set; }

		[JsonPropertyName("total_bonus")]
		public long TotalBonus { get; set; }

		[JsonPropertyName("all_table")]
		public int AllTable { get; set; }

		[JsonPropertyName("all_play_sec")]
		public long AllPlaySec { get; set; }

		[JsonPropertyName("next_rest_sec")]
		public long NextRestSec { get; set; }

		[JsonPropertyName("min_bet")]
		public long MinBet { get; set; }

		[JsonPropertyName("max_bet")]
		public long MaxBet { get; set; }

		[JsonPropertyName("avg_bet")]
		public long AvgBet { get; set; }

        [JsonPropertyName("create_time")]
		public DateTime CreateTime { get; set; }

		[JsonPropertyName("last_update_time")]
		public DateTime LastUpdateTime { get; set; }
	}
}

