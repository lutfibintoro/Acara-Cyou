using FluentResults;
using MediatR;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdQuery : IRequest<Result<StatusOrderByIdResponse>>
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
    }
}
