using FluentResults;
using MediatR;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormQuery : IRequest<Result<List<StatusOrderByLabelFormResponse>>>
    {
        public Guid UserId { get; set; }
        public string FormCustomUrl { get; set; } = string.Empty;
    }
}
