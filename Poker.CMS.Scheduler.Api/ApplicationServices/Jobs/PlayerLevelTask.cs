using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class PlayerLevelTask : IScheduledJob
    {
        private readonly IPlayerLevelService _service;
        private readonly ILogger<PlayerLevelTask> _logger;

        public PlayerLevelTask(
            IPlayerLevelService service,
            ILogger<PlayerLevelTask> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Hangfire 會定時呼叫這個方法
        /// </summary>
        public async Task ExecuteAsync()
        {
            try
            {
                await _service.UpdatePlayerLevelLogAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("PlayerLevelTask failed", ex);
            }
        }
    }
}
