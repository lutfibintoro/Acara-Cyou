using System.Net.Sockets;
using FastEndpoints;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WebServer.Infrastructures.Data;
using WebServer.Infrastructures.Data.Entities;
using static QRCoder.PayloadGenerator.SwissQrCode;

namespace WebServer.Features.Paymentso.DuitkuHook
{
    public class DuitkuHookCommandHandler : IRequestHandler<DuitkuHookCommand, Result>
    {
        private readonly ILogger<DuitkuHookCommandHandler> _logger;
        private readonly AcaraCyouDbContext _dbContext;
        private readonly DateTime _indonesiaTimeNow;

        public DuitkuHookCommandHandler(ILogger<DuitkuHookCommandHandler> logger, AcaraCyouDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<Result> Handle(DuitkuHookCommand request, CancellationToken cancellationToken)
        {
            OrderItem myOrderItem = await _dbContext.OrderItem
                .Where(dbOrderItem => dbOrderItem.OrderId == request.MerchantOrderId)
                .Where(dbOrderItem => dbOrderItem.Order.Invoice!.PaymentDetail!.PgReference == request.Reference)
                .Include(dbOrderItem => dbOrderItem.TicketCategory)
                .Include(dbOrderItem => dbOrderItem.Order)
                    .ThenInclude(dbOrder => dbOrder.Invoice)
                        .ThenInclude(dbInvoice => dbInvoice!.PaymentDetail)
                .FirstAsync(cancellationToken);

            // succes result code
            if (request.ResultCode.Equals("00"))
            {
                while (true)
                {
                    try
                    {
                        myOrderItem.Order.Status = OrderStatus.Success;
                        myOrderItem.Order.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.RowVersion++;

                        myOrderItem.Order.Invoice!.Status = InvoiceStatus.Paid;
                        myOrderItem.Order.Invoice!.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.Invoice!.RowVersion++;

                        myOrderItem.Order.Invoice.PaymentDetail!.PgTransactionId = request.PublisherOrderId;
                        myOrderItem.Order.Invoice.PaymentDetail!.PaidTotal = request.Amount;
                        myOrderItem.Order.Invoice.PaymentDetail!.Status = PaymentDetailStatus.Settlement;
                        myOrderItem.Order.Invoice.PaymentDetail!.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.Invoice.PaymentDetail!.CallbackAt = request.SettlementDate;
                        myOrderItem.Order.Invoice.PaymentDetail!.RowVersion++;

                        await _dbContext.SaveChangesAsync(cancellationToken);
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        _dbContext.ChangeTracker.Clear();

                        await Task.Delay(200, cancellationToken);

                        myOrderItem = await _dbContext.OrderItem
                            .Where(dbOrderItem => dbOrderItem.OrderId == request.MerchantOrderId)
                            .Where(dbOrderItem => dbOrderItem.Order.Invoice!.PaymentDetail!.PgReference == request.Reference)
                            .Include(dbOrderItem => dbOrderItem.TicketCategory)
                            .Include(dbOrderItem => dbOrderItem.Order)
                                .ThenInclude(dbOrder => dbOrder.Invoice)
                                    .ThenInclude(dbInvoice => dbInvoice!.PaymentDetail)
                            .FirstAsync(cancellationToken);
                    }
                }

                return Result.Ok();
            }

            // failed result code
            if (request.ResultCode.Equals("01"))
            {
                while (true)
                {
                    try
                    {
                        myOrderItem.TicketCategory.BookedQuota--;
                        myOrderItem.TicketCategory.RowVersion++;

                        myOrderItem.Order.Status = OrderStatus.Cancelled;
                        myOrderItem.Order.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.RowVersion++;

                        myOrderItem.Order.Invoice!.Status = InvoiceStatus.Unpaid;
                        myOrderItem.Order.Invoice!.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.Invoice!.RowVersion++;

                        myOrderItem.Order.Invoice.PaymentDetail!.PgTransactionId = request.PublisherOrderId;
                        myOrderItem.Order.Invoice.PaymentDetail!.PaidTotal = request.Amount;
                        myOrderItem.Order.Invoice.PaymentDetail!.Status = PaymentDetailStatus.Deny;
                        myOrderItem.Order.Invoice.PaymentDetail!.UpdatedAt = DateTime.UtcNow;
                        myOrderItem.Order.Invoice.PaymentDetail!.CallbackAt = DateTime.UtcNow;
                        myOrderItem.Order.Invoice.PaymentDetail!.RowVersion++;

                        await _dbContext.SaveChangesAsync(cancellationToken);
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        _dbContext.ChangeTracker.Clear();

                        await Task.Delay(200, cancellationToken);

                        myOrderItem = await _dbContext.OrderItem
                            .Where(dbOrderItem => dbOrderItem.OrderId == request.MerchantOrderId)
                            .Where(dbOrderItem => dbOrderItem.Order.Invoice!.PaymentDetail!.PgReference == request.Reference)
                            .Include(dbOrderItem => dbOrderItem.TicketCategory)
                            .Include(dbOrderItem => dbOrderItem.Order)
                                .ThenInclude(dbOrder => dbOrder.Invoice)
                                    .ThenInclude(dbInvoice => dbInvoice!.PaymentDetail)
                            .FirstAsync(cancellationToken);
                    }
                }

                return Result.Ok();
            }

            throw new NotImplementedException($"result code [{request.ResultCode}] not mapped");
        }
    }
}