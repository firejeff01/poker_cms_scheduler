namespace Poker.CMS.Scheduler.Infrastructure.IndexDefinitions.Interface
{
    public interface IMongoIndexDefinition
    {
        Task EnsureIndexesAsync();
    }
}
