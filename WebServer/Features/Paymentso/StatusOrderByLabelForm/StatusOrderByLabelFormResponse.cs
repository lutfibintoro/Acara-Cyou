using System.Text.Json.Serialization;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormResponse
    {
        public Guid OrderId { get; set; }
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
