using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog
{
    public class Filter
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public long?  Uid { get; set; }
        public AF? AF { get; set; } 
    }
}
