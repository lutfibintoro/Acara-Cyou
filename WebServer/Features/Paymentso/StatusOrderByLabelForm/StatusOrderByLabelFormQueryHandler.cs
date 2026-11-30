using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WebServer.Infrastructures.Data;
using WebServer.Infrastructures.Data.Entities;

namespace WebServer.Features.Paymentso.StatusOrderByLabelForm
{
    public class StatusOrderByLabelFormQueryHandler : IRequestHandler<StatusOrderByLabelFormQuery, Result<List<StatusOrderByLabelFormResponse>>>
    {
        private readonly ILogger<StatusOrderByLabelFormQueryHandler> _logger;
        private readonly AcaraCyouDbContext _dbContext;

        public StatusOrderByLabelFormQueryHandler(ILogger<StatusOrderByLabelFormQueryHandler> logger, AcaraCyouDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<Result<List<StatusOrderByLabelFormResponse>>> Handle(StatusOrderByLabelFormQuery request, CancellationToken cancellationToken)
        {
            List<StatusOrderByLabelFormResponse> myOrderStatus = await _dbContext.Order
                .AsNoTracking()
                .Where(dbOrder => dbOrder.AcaraCyouUserId == request.UserId)
                .Where(dbOrder => dbOrder.OrderItems
                    .Any(dbOrderItem => dbOrderItem.TicketCategory.Event.FormCustomUrl == request.FormCustomUrl))
                .Select(dbOrder => new StatusOrderByLabelFormResponse()
                {
                    OrderId = dbOrder.Id,
                    OrderStatus = dbOrder.Status == OrderStatus.Success ? OrderStatusResponse.Success :
                                  dbOrder.Status == OrderStatus.Pending ? OrderStatusResponse.Pending :
                                  dbOrder.Status == OrderStatus.Cancelled ? OrderStatusResponse.Cancelled : OrderStatusResponse.Cancelled
                })
                .ToListAsync(cancellationToken);

            return Result.Ok(myOrderStatus);
        }
    }
}