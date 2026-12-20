namespace WebServer.Shared.Notifications.SendTransactionalNotification
{
    public class NotificationSendRequest
    {
        public SenderContactInfo SenderInfo { get; set; } = new();
        public List<ReceiverContactInfo> ReceiverInfo { get; set; } = [];
        public FileInfo FileInfo { get; set; } = new();
        public string Subject { get; set; } = string.Empty;
        public string HtmlContent { get; set; } = string.Empty;
    }

    public class SenderContactInfo
    {
        public string SenderContact { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
    }

    public class ReceiverContactInfo
    {
        public string ReceiverContact { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
    }

    public class FileInfo
    {
        public string ContentType { get; set; } = string.Empty;
        public string Filename { get; set; } = string.Empty;
        public string ContentID { get; set; } = string.Empty;
        public string Base64Content { get; set; } = string.Empty;
    }
}