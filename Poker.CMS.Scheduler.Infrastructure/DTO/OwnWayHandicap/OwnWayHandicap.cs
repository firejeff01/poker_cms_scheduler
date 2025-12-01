namespace Poker.CMS.Scheduler.Infrastructure.DTO.OwnWayHandicap
{
    public sealed class OwnWayHandicap
    {
        public long Uid { get; set; }
        public string MasterPlayer { get; set; } = "";
        public string TableMates { get; set; } = "";
        public string RoundIdList { get; set; } = "";
        public int OwnWayScore { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}

