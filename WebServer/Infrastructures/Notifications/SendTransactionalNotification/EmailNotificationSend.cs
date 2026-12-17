using System.Text.Json.Nodes;
using FluentResults;
using WebServer.Extensions;
using WebServer.Infrastructures.ResultError;
using WebServer.Shared.Notifications.SendTransactionalNotification;

namespace WebServer.Infrastructures.Notifications.SendTransactionalNotification
{
    public class EmailNotificationSend : INotificationSend
    {
        private readonly ILogger<EmailNotificationSend> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public EmailNotificationSend(ILogger<EmailNotificationSend> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public NotificationSendChannel NotificationSendChannel => NotificationSendChannel.Email;

        public async Task<Result<NotificationSendResponse>> SendMessageAsync(NotificationSendRequest request, CancellationToken ct)
        {
            string apiKey = _configuration["ApplicationEmail:Brevo:ApiKey"]!;
            Dictionary<string, object> requestBody = [];

            requestBody.Add("sender", new Dictionary<string, object>()
            {
                ["name"] = request.SenderInfo.SenderName,
                ["email"] = request.SenderInfo.SenderContact
            });
            requestBody.Add("to", request.ReceiverInfo.Select(r => new Dictionary<string, object>
            {
                ["name"] = r.ReceiverName,
                ["email"] = r.ReceiverContact
            }).ToArray());
            requestBody.Add("subject", request.Subject);
            requestBody.Add("htmlContent", request.HtmlContent);

            HttpClient client = _httpClientFactory.CreateClient(ApplicationHttpClient.ConstantHttpName.BrevoEmail);
            using (HttpResponseMessage response = await client.PostAsJsonAsync<Dictionary<string, object>>("", requestBody, ct))
            {
                if (response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    return Result.Ok(new NotificationSendResponse());
                }

                JsonNode jsonResponse = (await response.Content.ReadFromJsonAsync<JsonNode>(ct))!;
                ThirdPartError<JsonNode> responseError = new("email notification", jsonResponse, null, FluentValidation.Severity.Error);
                return Result.Fail<NotificationSendResponse>(responseError);
            }
        }
    }
}
