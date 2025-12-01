using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.DTO.RoundHourlySummary
{
    public class Filter
    {
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public long? Uid { get; set; }
    }
}
