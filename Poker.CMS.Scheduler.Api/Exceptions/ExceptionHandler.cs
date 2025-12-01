using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using Poker.CMS.Scheduler.Api.Exceptions.Interface;
using Poker.CMS.Scheduler.Api.Models.Response;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Scheduler.Shared.Settings;
using Poker.CMS.Scheduler.Domain.Services.Interface;

namespace Poker.CMS.Scheduler.Api.Exceptions
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;

        private readonly INotifyService _notifyService;

        private readonly Telegram _telegram;

        public ExceptionHandler(
            ILogger<ExceptionHandler> logger,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            INotifyService notifyService,
            IOptions<AppSettings> appSettings)
        {
            _logger = logger;
            _notifyService = notifyService;
            _telegram = appSettings.Value.telegram;
        }

        public async Task<(HttpStatusCode statusCode, string content)> HandleExceptionAsync(Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError; // 500 if unexpected

            var errorResponse = new BaseFormResponse
            {
                Result = false,
            };

            switch (exception)
            {
                case DbOperationException:
                    statusCode = HttpStatusCode.InternalServerError;
                    errorResponse.Msg = exception.Message;
                    await SendExceptionToTelegramAsync(exception);
                    break;

                case HttpRequestException:
                    statusCode = ((HttpRequestException)exception).StatusCode ?? HttpStatusCode.BadGateway;
                    errorResponse.Msg = exception.Message;
                    await SendExceptionToTelegramAsync(exception);
                    break;

                default:
                    await SendExceptionToTelegramAsync(exception);
                    _logger.LogError(exception, "Unhandled exception occurred.");
                    break;
            }

            var result = JsonSerializer.Serialize(errorResponse);

            return (statusCode, result);
        }

        private async Task SendExceptionToTelegramAsync(Exception exception)
        {
            if (_telegram.Enable == false)
            {
                return;
            }

            await _notifyService.AlertAsync(exception);
        }

    }
}
