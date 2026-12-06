using System.ComponentModel.DataAnnotations;
using FastEndpoints;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookRequest
    {
        [Required, FromForm]
        public Body Body { get; set; } = null!;
    }

    public class Body
    {
        [Required]
        public string MerchantCode { get; set; } = string.Empty;
        [Required]
        public int Amount { get; set; }
        [Required]
        public string MerchantOrderId { get; set; } = string.Empty;
        [Required]
        public string ProductDetails { get; set; } = string.Empty;
        [Required]
        public string PaymentCode { get; set; } = string.Empty;
        [Required]
        public string ResultCode { get; set; } = string.Empty;
        [Required]
        public string MerchantUserId { get; set; } = string.Empty;
        [Required]
        public string Reference { get; set; } = string.Empty;
        [Required]
        public string Signature { get; set; } = string.Empty;
        [Required]
        public string PublisherOrderId { get; set; } = string.Empty;
        [Required]
        public string SpUserHash { get; set; } = string.Empty;
        [Required]
        public DateTime SettlementDate { get; set; }
        [Required]
        public string IssuerCode { get; set; } = string.Empty;
        [Required]
        public string CustomerName { get; set; } = string.Empty;
    }
}
