using System.Text.Json.Serialization;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdResponse
    {
        public Guid OrderId { get; set; }
        public string FormCustomUrl { get; set; } = string.Empty;
        public string Va { get; set; } = string.Empty;
        public string QrString { get; set; } = string.Empty;
        public OrderStatusResponse OrderStatus { get; set; }
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OrderStatusResponse
    {
        Success,
        Pending,
        Cancelled
    }
}
