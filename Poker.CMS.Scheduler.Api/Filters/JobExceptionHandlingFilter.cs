using Hangfire.Server;
using Poker.CMS.Scheduler.Api.Exceptions.Interface;

namespace Poker.CMS.Scheduler.Api.Filters
{
    public class JobExceptionHandlingFilter : IServerFilter
    {
        private readonly IExceptionHandler _exceptionHandler;
        private readonly ILogger<JobExceptionHandlingFilter> _logger;

        public JobExceptionHandlingFilter(IExceptionHandler exceptionHandler, ILogger<JobExceptionHandlingFilter> logger)
        {
            _exceptionHandler = exceptionHandler;
            _logger = logger;
        }

        public void OnPerforming(PerformingContext filterContext)
        {
            // Logic before job execution
        }

        public void OnPerformed(PerformedContext filterContext)
        {
            if (filterContext.Exception != null)
            {
                _logger.LogError(filterContext.Exception, "[Job] Unhandled exception occurred in Hangfire job.");

                Task.Run(async () =>
                {
                    await _exceptionHandler.HandleExceptionAsync(filterContext.Exception);
                });
            }
        }

    }
}
