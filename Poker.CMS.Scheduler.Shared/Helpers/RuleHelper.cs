namespace Poker.CMS.Scheduler.Domain.Helper
{
    public static class RuleHelper
    {
        public static bool Compare(decimal value, decimal threshold, string comparison)
        {
            return comparison switch
            {
                "gte" => value >= threshold,
                "lte" => value <= threshold,
                "gt" => value > threshold,
                "lt" => value < threshold,
                "eq" => value == threshold,
                "neq" => value != threshold,
                _ => false
            };
        }
    }
}
