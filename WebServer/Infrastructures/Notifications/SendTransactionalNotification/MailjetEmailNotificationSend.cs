using System.Text.Json.Nodes;
using FluentResults;
using WebServer.Extensions;
using WebServer.Infrastructures.ResultError;
using WebServer.Shared.Notifications.SendTransactionalNotification;

namespace WebServer.Infrastructures.Notifications.SendTransactionalNotification
{
    public class MailjetEmailNotificationSend : INotificationSend
    {
        private readonly ILogger<MailjetEmailNotificationSend> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public MailjetEmailNotificationSend(ILogger<MailjetEmailNotificationSend> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public NotificationSendChannel NotificationSendChannel => NotificationSendChannel.MailjetEmail;

        public async Task<Result<NotificationSendResponse>> SendMessageAsync(NotificationSendRequest request, CancellationToken ct)
        {
            Dictionary<string, object> requestBody = [];

            requestBody.Add("Messages", new Dictionary<string, object>[]
            {
                new Dictionary<string, object>()
                {
                    ["From"] = new Dictionary<string, object>
                    {
                        ["Email"] = request.SenderInfo.SenderContact,
                        ["Name"] = request.SenderInfo.SenderName
                    },
                    ["To"] = request.ReceiverInfo.Select(r => new Dictionary<string, object>
                    {
                        ["Email"] = r.ReceiverContact,
                        ["Name"] = r.ReceiverName
                    }).ToArray(),
                    ["Subject"] = request.Subject,
                    ["TextPart"] = "",
                    ["HTMLPart"] = request.HtmlContent,
                    ["InlinedAttachments"] = new Dictionary<string, object>[]
                    {
                        new Dictionary<string, object>
                        {
                            ["ContentType"] = request.FileInfo.ContentType,
                            ["Filename"] = request.FileInfo.Filename,
                            ["ContentID"] = request.FileInfo.ContentID,
                            ["Base64Content"] = request.FileInfo.Base64Content
                        }
                    }
                }
            });

            HttpClient client = _httpClientFactory.CreateClient(ApplicationHttpClient.ConstantHttpName.MailjetEmail);
            using (HttpResponseMessage response = await client.PostAsJsonAsync<Dictionary<string, object>>("", requestBody, ct))
            {
                if (response.StatusCode == System.Net.HttpStatusCode.OK || response.IsSuccessStatusCode)
                {
                    return Result.Ok(new NotificationSendResponse());
                }

                JsonNode jsonResponse = (await response.Content.ReadFromJsonAsync<JsonNode>(ct))!;
                ThirdPartError<JsonNode> responseError = new("mailjet notification", jsonResponse, null, FluentValidation.Severity.Error);
                return Result.Fail<NotificationSendResponse>(responseError);
            }
        }
    }
}
