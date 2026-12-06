using System.ComponentModel.DataAnnotations;
using FluentResults;
using MediatR;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookCommand : IRequest<Result>
    {
        public string MerchantCode { get; set; } = string.Empty;
        public int Amount { get; set; }
        public Guid MerchantOrderId { get; set; }
        public string ProductDetails { get; set; } = string.Empty;
        public string PaymentCode { get; set; } = string.Empty;
        public string ResultCode { get; set; } = string.Empty;
        public string MerchantUserId { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
        public string PublisherOrderId { get; set; } = string.Empty;
        public string SpUserHash { get; set; } = string.Empty;
        public DateTime SettlementDate { get; set; }
        public string IssuerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
    }
}
