using System.Text.Json.Serialization;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup
{
    public class RoundSeatLog
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("cup_id")]
        public int CupId { get; set; }

        [JsonPropertyName("round_id")]
        public string RoundId { get; set; }

        [JsonPropertyName("server_id")]
        public CupServerId ServerId { get; set; }

        [JsonPropertyName("server_nickname")]
        public string ServerNickname { get; set; }

        [JsonPropertyName("table_id")]
        public long TableId { get; set; }

        [JsonPropertyName("seat_id")]
        public int SeatId { get; set; }

        [JsonPropertyName("ga_id")]
        public int GaId { get; set; }

        [JsonPropertyName("agent_id")]
        public int AgentId { get; set; }

        [JsonPropertyName("uid")]
        public long Uid { get; set; }

        [JsonPropertyName("card")]
        public string Card { get; set; }

        [JsonPropertyName("max_card_0")]
        public string MaxCard0 { get; set; }

        [JsonPropertyName("max_card_1")]
        public string MaxCard1 { get; set; }

        [JsonPropertyName("max_card_2")]
        public string MaxCard2 { get; set; }

        [JsonPropertyName("AF")]
        public int AF { get; set; }

        [JsonPropertyName("contribution")]
        public long Contribution { get; set; }

        [JsonPropertyName("contribution_ratio")]
        public long ContributionRatio { get; set; }

        [JsonPropertyName("pots_all_gold")]
        public long PotsAllGold { get; set; }

        [JsonPropertyName("gold_old")]
        public long GoldOld { get; set; }

        [JsonPropertyName("gold_add")]
        public long GoldAdd { get; set; }

        [JsonPropertyName("gold_new")]
        public long GoldNew { get; set; }

        [JsonPropertyName("round_start_time")]
        public DateTime RoundStartTime { get; set; }

        [JsonPropertyName("round_end_time")]
        public DateTime RoundEndTime { get; set; }

        [JsonPropertyName("winner_nickname")]
        public string WinnerNickname { get; set; }

        [JsonPropertyName("max_card_type")]
        public int MaxCardType { get; set; }

        [JsonPropertyName("max_card_score")]
        public int MaxCardScore { get; set; }

        [JsonPropertyName("fl")]
        public int Fl { get; set; }

        [JsonPropertyName("ante_gold")]
        public int AnteGold { get; set; }

        [JsonPropertyName("sb_gold")]
        public int SbGold { get; set; }

        [JsonPropertyName("bb_gold")]
        public int BbGold { get; set; }

        [JsonPropertyName("company_name")]
        public string CompanyName { get; set; }

        [JsonPropertyName("client_uid")]
        public long ClientUid { get; set; }

        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        [JsonPropertyName("board_card_0")]
        public string BoardCard0 { get; set; }

        [JsonPropertyName("board_card_1")]
        public string BoardCard1 { get; set; }

        [JsonPropertyName("board_card_2")]
        public string BoardCard2 { get; set; }

        [JsonPropertyName("release_water_fl")]
        public int ReleaseWaterFl { get; set; }

        [JsonPropertyName("ip")]
        public string Ip { get; set; }

        [JsonPropertyName("machine_code")]
        public string MachineCode { get; set; }

        [JsonPropertyName("all_in_sec")]
        public string AllInSec { get; set; }

        [JsonPropertyName("bet_time")]
        public short BetTime { get; set; }

        [JsonPropertyName("avg_bet_sec")]
        public int AvgBetSec { get; set; }

        [JsonPropertyName("avg_bet_error_sec")]
        public int AvgBetErrorSec { get; set; }

        [JsonPropertyName("seat_sort")]
        public SeatSort SeatSort { get; set; }
    }
}
