using System.Net;

namespace Poker.CMS.Scheduler.Api.Exceptions.Interface
{
    public interface IExceptionHandler
    {
        Task<(HttpStatusCode statusCode, string content)> HandleExceptionAsync(Exception exception);
    }
}
