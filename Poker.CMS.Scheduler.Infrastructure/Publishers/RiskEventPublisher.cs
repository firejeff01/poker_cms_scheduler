using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Poker.CMS.Scheduler.Infrastructure.Publishers.Interface;
using Poker.CMS.Scheduler.Shared.Settings;

namespace Poker.CMS.Scheduler.Infrastructure.Publishers
{
    public class RiskEventPublisher : IRiskEventPublisher
    {
        private readonly ILogger<RiskEventPublisher> _logger;

        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public RiskEventPublisher(
            HttpClient httpClient,
            IOptions<AppSettings> appSettings,
            ILogger<RiskEventPublisher> logger)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(appSettings.Value.Urls.Main);
            _apiUrl = "/api/main/signalr/send";
            _logger = logger;
        }

        public async Task PublishAsync()
        {
            _logger.LogInformation("PublishAsync Start");
            var dto = new SignalRDto
            {
                EventName = "RefreshUnhandledCount",
                Payload = new { }
            };

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiUrl, content);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation($"Response {response.EnsureSuccessStatusCode()}");

        }

    }

    public class SignalRDto
    {
        [JsonPropertyName("event_name")]
        public string EventName { get; set; }

        [JsonPropertyName("payload")]
        public object Payload { get; set; }
    }

}
