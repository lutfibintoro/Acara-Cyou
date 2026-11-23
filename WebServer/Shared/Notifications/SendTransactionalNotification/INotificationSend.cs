using FluentResults;

namespace WebServer.Shared.Notifications.SendTransactionalNotification
{
    public interface INotificationSend
    {
        public NotificationSendChannel NotificationSendChannel { get; }
        public Task<Result<NotificationSendResponse>> SendMessageAsync(NotificationSendRequest request, CancellationToken ct);
    }
}
