namespace Poker.CMS.Scheduler.Domain.Services.Interface
{
    public interface IAllinService
    {
        Task<IEnumerable<long>> GetAllinAnomalousPlayersAsync();
    }
}
