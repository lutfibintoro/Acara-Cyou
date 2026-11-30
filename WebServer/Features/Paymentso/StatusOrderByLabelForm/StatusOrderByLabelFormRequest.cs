using System.ComponentModel.DataAnnotations;
using FastEndpoints;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormRequest
    {
        [Required, RouteParam]
        public string FormCustomUrl { get; set; } = string.Empty;
    }
}
