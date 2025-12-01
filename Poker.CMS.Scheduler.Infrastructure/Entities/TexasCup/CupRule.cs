using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
	public class CupRule
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("server_id")]
		public CupServerId ServerId { get; set; }

		[JsonPropertyName("agent_id")]
		public string AgentId { get; set; }

		[JsonPropertyName("type")]
		public CupType Type { get; set; }

		/// <summary>
		/// 多語系 JSON 字串
		/// </summary>
		[JsonPropertyName("lang_p")]
		public string LangP { get; set; }

		/// <summary>
		/// 允許使用的門票 id 列表(以逗號分隔)
		/// </summary>
		[JsonPropertyName("ticket_id")]
		public string TicketId { get; set; }

		[JsonPropertyName("register_gold")]
		public long RegisterGold { get; set; }

		[JsonPropertyName("register_min_player")]
		public int RegisterMinPlayer { get; set; }

		[JsonPropertyName("register_max_player")]
		public int RegisterMaxPlayer { get; set; }

		[JsonPropertyName("min_bonus")]
		public long MinBonus { get; set; }

		[JsonPropertyName("start_gold")]
		public long StartGold { get; set; }

		[JsonPropertyName("max_seat")]
		public int MaxSeat { get; set; }

		[JsonPropertyName("blind_id")]
		public int BlindId { get; set; }

		[JsonPropertyName("max_lv")]
		public int MaxLv { get; set; }

		[JsonPropertyName("rake")]
		public long Rake { get; set; }

		[JsonPropertyName("rake_rake")]
		public long RakeRake { get; set; }

		[JsonPropertyName("bonus_rake")]
		public long BonusRake { get; set; }

		[JsonPropertyName("money_places")]
		public int MoneyPlaces { get; set; }

		[JsonPropertyName("bubble_ppl")]
		public int BubblePpl { get; set; }

		[JsonPropertyName("ip_check_fl")]
		public int IpCheckFl { get; set; }

		[JsonPropertyName("mi_card_fl")]
		public int MiCardFl { get; set; }

		[JsonPropertyName("multi_dealt_fl")]
		public int MultiDealtFl { get; set; }

		[JsonPropertyName("rabbiting_fl")]
		public int RabbitingFl { get; set; }

		[JsonPropertyName("straddle_fl")]
		public int StraddleFl { get; set; }

		[JsonPropertyName("win_rate_fl")]
		public int WinRateFl { get; set; }

		[JsonPropertyName("time_bank_fl")]
		public int TimeBankFl { get; set; }

		[JsonPropertyName("emoji_fl")]
		public int EmojiFl { get; set; }

		[JsonPropertyName("self_flop_fl")]
		public int SelfFlopFl { get; set; }

		[JsonPropertyName("chat_fl")]
		public int ChatFl { get; set; }

		[JsonPropertyName("top_fl")]
		public int TopFl { get; set; }

		[JsonPropertyName("payout_deal_fl")]
		public int PayoutDealFl { get; set; }

		[JsonPropertyName("again_register_time")]
		public int AgainRegisterTime { get; set; }

		[JsonPropertyName("register_sec")]
		public long RegisterSec { get; set; }

		[JsonPropertyName("register_delay_lv")]
		public int RegisterDelayLv { get; set; }

		[JsonPropertyName("wait_bet_sec")]
		public int WaitBetSec { get; set; }

		[JsonPropertyName("max_time_bank_sec")]
		public int MaxTimeBankSec { get; set; }

		[JsonPropertyName("select_seat_sec")]
		public int SelectSeatSec { get; set; }

		[JsonPropertyName("event_time")]
		public DateTime EventTime { get; set; }

		[JsonPropertyName("play_sec")]
		public int PlaySec { get; set; }

		[JsonPropertyName("rest_sec")]
		public int RestSec { get; set; }

		[JsonPropertyName("start_time")]
		public DateTime StartTime { get; set; }

		[JsonPropertyName("sd1")]
		public int Sd1 { get; set; }

		[JsonPropertyName("sd2")]
		public int Sd2 { get; set; }

		[JsonPropertyName("create_time")]
		public DateTime CreateTime { get; set; }

		[JsonPropertyName("update_time")]
		public DateTime? LastUpdateTime { get; set; }

		[JsonPropertyName("del_fl")]
		public int DelFl { get; set; }
	}
}

