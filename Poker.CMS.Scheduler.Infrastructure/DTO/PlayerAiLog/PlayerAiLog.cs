namespace Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAiLog
{
    public sealed class PlayerAiLog
    {
        public long Uid { get; set; }
        public string MainPlayer { get; set; } = ""; 
        public int TotalRounds { get; set; }
        public decimal AverageBetSeconds { get; set; }
        public decimal AverageBetDeviationSeconds { get; set; }
        public long Profit { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}

