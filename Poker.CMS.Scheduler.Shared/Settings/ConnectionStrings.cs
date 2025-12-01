namespace Poker.CMS.Scheduler.Shared.Settings
{
    public class ConnectionStrings
    {
        public required MySqlConnections MySQL { get; set; }

        public required MongoDbConnections MongoDB { get; set; }

    }
}
