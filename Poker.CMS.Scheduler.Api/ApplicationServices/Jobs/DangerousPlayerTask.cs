using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class DangerousPlayerTask : IScheduledJob
    {
        private readonly IOneWayHandicapService _oneWayService;
        private readonly IAllinService _allinService;
        private readonly ISuspiciousPlayerService _suspiciousPlayerService;
        private readonly ILogger<DangerousPlayerTask> _logger;

        public DangerousPlayerTask(
            IOneWayHandicapService oneWayService,
            IAllinService allinService,
            ISuspiciousPlayerService suspiciousPlayerService,
            ILogger<DangerousPlayerTask> logger)
        {
            _oneWayService = oneWayService;
            _allinService = allinService;
            _suspiciousPlayerService = suspiciousPlayerService;
            _logger = logger;
        }

        /// <summary>
        /// Hangfire 會定時呼叫這個方法
        /// </summary>
        public async Task ExecuteAsync()
        {            
            try
            {
                var suspiciousUids = await _oneWayService.UpdateOneWayHandicapAsync();

                var allInUids = await _allinService.GetAllinAnomalousPlayersAsync();

                suspiciousUids = suspiciousUids.Union(allInUids).ToList();

                await _suspiciousPlayerService.UpdatePlayerFeaturesAsync(suspiciousUids);
            }
            catch (Exception ex)
            {
                throw new Exception("PlayerLevelTask failed", ex);
            }
        }
    }
}
