namespace Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2
{
    public class PlayerFeatureThreshold
    {
        public int Id { get; set; }
        public string FeatureName { get; set; }
        public decimal ThresholdValue { get; set; }
        public string Comparison { get; set; }
        public string Description { get; set; }
        public DateTime CreateTime { get; set; }
        public int CreateUser { get; set; }
        public DateTime UpdateTime { get; set; }
        public int UpdateUser { get; set; }
    }
}
