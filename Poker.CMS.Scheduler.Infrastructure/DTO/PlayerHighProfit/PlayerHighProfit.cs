namespace Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit
{
    public sealed class PlayerHighProfit
    {
        public long Uid { get; set; }
        public string Account { get; set; } = "";
        public string Nickname { get; set; } = "";
        public long Profit { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}

