using System.ComponentModel.DataAnnotations;
using FastEndpoints;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdRequest
    {
        [Required, RouteParam]
        public Guid OrderId { get; set; }
    }
}
