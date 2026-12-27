using System.Globalization;
using FluentResults;
using FluentValidation;
using Hangfire;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WebServer.Infrastructures.Data;
using WebServer.Infrastructures.Data.Entities;
using WebServer.Infrastructures.ResultError;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdQueryHandler : IRequestHandler<StatusOrderByIdQuery, Result<StatusOrderByIdResponse>>
    {
        private readonly ILogger<StatusOrderByIdQueryHandler> _logger;
        private readonly AcaraCyouDbContext _dbContext;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IConfiguration _configuration;

        public StatusOrderByIdQueryHandler(ILogger<StatusOrderByIdQueryHandler> logger, AcaraCyouDbContext dbContext, IBackgroundJobClient backgroundJobClient, IConfiguration configuration)
        {
            _logger = logger;
            _dbContext = dbContext;
            _backgroundJobClient = backgroundJobClient;
            _configuration = configuration;
        }

        public async Task<Result<StatusOrderByIdResponse>> Handle(StatusOrderByIdQuery request, CancellationToken cancellationToken)
        {
            Order? myOrder = await _dbContext.Order
                .AsNoTracking()
                .Where(dbOrder => dbOrder.Id == request.OrderId)
                .Include(dbOrder => dbOrder.Invoice)
                    .ThenInclude(dbInvoice => dbInvoice!.PaymentDetail)
                .FirstOrDefaultAsync(cancellationToken);

            if (myOrder is null)
            {
                NotFoundError<Guid> notFoundError = new("orderId", request.OrderId, null, Severity.Error);
                return Result.Fail<StatusOrderByIdResponse>(notFoundError);
            }
            if (myOrder.AcaraCyouUserId != request.UserId)
            {
                ForbiddenError<Guid> forbiddenError = new("userId", request.UserId, null, Severity.Error);
                return Result.Fail<StatusOrderByIdResponse>(forbiddenError);
            }

            Infrastructures.Data.Entities.Event? myEvent = await _dbContext.Event
                .AsNoTracking()
                .Where(dbEvent => dbEvent.TicketCategorys
                    .Any(dbTicketCategory => dbTicketCategory.OrderItems
                        .Any(dbOrderItem => dbOrderItem.OrderId == request.OrderId)))
                .Select(dbEvent => new Infrastructures.Data.Entities.Event()
                {
                    Title = dbEvent.Title,
                    FormCustomUrl = dbEvent.FormCustomUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (myEvent is null)
            {
                return Result.Ok(new StatusOrderByIdResponse()
                {
                    OrderId = myOrder.Id,
                    FormCustomUrl = myEvent?.FormCustomUrl ?? string.Empty,
                    Va = myOrder.Invoice?.PaymentDetail?.Va ?? string.Empty,
                    QrString = myOrder.Invoice?.PaymentDetail?.QrString ?? string.Empty,
                    OrderStatus = myOrder.Status switch
                    {
                        OrderStatus.Success => OrderStatusResponse.Success,
                        OrderStatus.Pending => OrderStatusResponse.Pending,
                        OrderStatus.Cancelled => OrderStatusResponse.Cancelled,
                        _ => OrderStatusResponse.Cancelled
                    },
                    NamePJP = myOrder.Invoice?.PaymentDetail?.PgMethod ?? string.Empty,
                    DueAt = myOrder.Invoice?.DueAt ?? DateTime.MinValue,
                    AmountDue = (int)(myOrder.Invoice?.PaymentDetail?.PaidTotal ?? 0m)
                });
            }

            if ((myOrder.IsEmailSend == false) && (myOrder.Status == OrderStatus.Success))
            {
                TicketCategory myTicketCategory = await _dbContext.TicketCategory
                    .AsNoTracking()
                    .Where(dbTicketCategory => dbTicketCategory.OrderItems
                        .Any(dbOrderItem => dbOrderItem.OrderId == request.OrderId))
                    .Select(dbTicketCategory => new TicketCategory()
                    {
                        Id = dbTicketCategory.Id,
                        Category = dbTicketCategory.Category,
                        ParticipantNotice = dbTicketCategory.ParticipantNotice,
                        PriceOne = dbTicketCategory.PriceOne
                    })
                    .FirstAsync(cancellationToken);

                AcaraCyouUser myUser = await _dbContext.AcaraCyouUser
                    .AsNoTracking()
                    .Where(dbUser => dbUser.Id == request.UserId)
                    .Select(dbUser => new AcaraCyouUser()
                    {
                        Id = dbUser.Id,
                        Email = dbUser.Email,
                        UserName = dbUser.UserName
                    })
                    .FirstAsync(cancellationToken);

                Guid orderId = myOrder.Id;
                string senderEmail = _configuration["ApplicationEmail:Brevo:TicketSendersAddress"]!;
                string qrString = $"{myUser.Id}+{myOrder.Id}+{myTicketCategory.Id}";
                string senderName = $"registrasi {myEvent.Title}";
                string subject = $"tiket {myTicketCategory.Category}";
                string htmlContent = CreateHtmlContent(qrString, myOrder, myTicketCategory, myUser, myEvent);
                List<(string email, string name)> receiver =
                [
                    (myUser.Email!, myUser.UserName!)
                ];
                _backgroundJobClient.Enqueue<StatusOrderByIdBackgroundJob>(bj => bj.SendEmailAndUpdateStatusAsync(qrString, orderId, senderEmail, senderName, receiver, subject, htmlContent));
            }

            return Result.Ok(new StatusOrderByIdResponse()
            {
                OrderId = myOrder.Id,
                FormCustomUrl = myEvent.FormCustomUrl,
                Va = myOrder.Invoice?.PaymentDetail?.Va ?? string.Empty,
                QrString = myOrder.Invoice?.PaymentDetail?.QrString ?? string.Empty,
                OrderStatus = myOrder.Status switch
                {
                    OrderStatus.Success => OrderStatusResponse.Success,
                    OrderStatus.Pending => OrderStatusResponse.Pending,
                    OrderStatus.Cancelled => OrderStatusResponse.Cancelled,
                    _ => OrderStatusResponse.Cancelled
                },
                NamePJP = myOrder.Invoice?.PaymentDetail?.PgMethod ?? string.Empty,
                DueAt = myOrder.Invoice?.DueAt ?? DateTime.MinValue,
                AmountDue = (int)(myOrder.Invoice?.PaymentDetail?.PaidTotal ?? 0m)
            });
        }

        #region html content
        private static string CreateHtmlContent(string qrString, Order myOrder, TicketCategory myTicketCategory, AcaraCyouUser myUser, Infrastructures.Data.Entities.Event myEvent)
        {
            return $$"""
                <html>
                <head></head>
                <body style="margin: 0; padding: 0; background-color: #f4f6f8; font-family: Arial, Helvetica, sans-serif; color: #333333;">
                  <!-- Container Utama -->
                  <table width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color: #f4f6f8; padding: 24px 12px;">
                    <tr>
                      <td align="center">

                        <!-- Kartu Konten -->
                        <table width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width: 600px; background-color: #ffffff; border-radius: 8px; overflow: hidden; border: 1px solid #e2e8f0;">

                          <!-- Header -->
                          <tr>
                            <td style="background-color: #2563eb; padding: 24px; text-align: center; color: #ffffff;">
                              <h1 style="margin: 0; font-size: 20px; font-weight: bold;">tiket event!</h1>
                            </td>
                          </tr>

                          <!-- Isi Body -->
                          <tr>
                            <td style="padding: 28px 24px;">

                              <!-- Sapaan -->
                              <p style="margin: 0 0 12px 0; font-size: 16px; font-weight: bold;">
                                Halo, Selamat Bergabung [{{myUser.UserName}}]!
                              </p>
                              <p style="margin: 0 0 24px 0; font-size: 14px; line-height: 1.5; color: #555555;">
                                Terima kasih telah mendaftar. Berikut adalah detail pendaftaranmu di event <strong>[{{myEvent.Title}}]</strong>:
                              </p>

                              <!-- Detail Pendaftaran (Urutan Umum Transaksi) -->
                              <table width="100%" cellpadding="8" cellspacing="0" border="0" style="border-collapse: collapse; font-size: 14px; margin-bottom: 24px;">
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666; width: 40%;">Invoice ID</td>
                                  <td style="font-weight: bold; text-align: right;">[{{myOrder.Invoice!.InvoiceNumber}}]</td>
                                </tr>
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666;">Tanggal Transaksi</td>
                                  <td style="text-align: right;">[{{myOrder.Invoice.PaymentDetail!.UpdatedAt.ToString("dd MMM yyyy, HH:mm", new CultureInfo("en-US"))}} WIB]</td>
                                </tr>
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666;">Status Pembayaran</td>
                                  <td style="text-align: right;">
                                    <span style="background-color: #dcfce7; color: #166534; padding: 3px 8px; border-radius: 4px; font-size: 12px; font-weight: bold;">
                                      [LUNAS]
                                    </span>
                                  </td>
                                </tr>
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666;">Kategori Tiket</td>
                                  <td style="text-align: right; font-weight: bold;">[{{myTicketCategory.Category}}]</td>
                                </tr>
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666;">Harga Tiket</td>
                                  <td style="text-align: right;">[{{myOrder.TotalItemPrice.ToString("C0", new CultureInfo("id-ID"))}}]</td>
                                </tr>
                                <tr style="border-bottom: 1px solid #eeeeee;">
                                  <td style="color: #666666;">Biaya Admin</td>
                                  <td style="text-align: right;">[{{myOrder.Invoice.PaymentDetail.PgFee.ToString("C0", new CultureInfo("id-ID"))}}]</td>
                                </tr>
                                <tr style="background-color: #f8fafc;">
                                  <td style="font-weight: bold; color: #111111; padding-top: 12px; padding-bottom: 12px;">Total Bayar</td>
                                  <td style="font-weight: bold; color: #2563eb; font-size: 16px; text-align: right; padding-top: 12px; padding-bottom: 12px;">[{{myOrder.Invoice.PaymentDetail.PaidTotal.ToString("C0", new CultureInfo("id-ID"))}}]</td>
                                </tr>
                              </table>

                              <!-- Deskripsi -->
                              <div style="background-color: #f8fafc; border-left: 4px solid #2563eb; padding: 14px 16px; margin-bottom: 24px; border-radius: 0 4px 4px 0;">
                                <p style="margin: 0 0 6px 0; font-size: 13px; font-weight: bold; color: #111111;">Deskripsi / Informasi Acara</p>
                                <p style="margin: 0; font-size: 13px; line-height: 1.5; color: #555555;">
                                  {{myTicketCategory.ParticipantNotice}}
                                </p>
                              </div>

                              <!-- Bagian E-Ticket & QR Code -->
                              <table width="100%" cellpadding="0" cellspacing="0" border="0" style="border: 2px dashed #cbd5e1; border-radius: 8px; padding: 20px; text-align: center;">
                                <tr>
                                  <td>
                                    <p style="margin: 0 0 4px 0; font-size: 12px; text-transform: uppercase; letter-spacing: 1px; color: #64748b; font-weight: bold;">
                                      E-Ticket
                                    </p>
                                    <p style="margin: 0 0 16px 0; font-size: 13px; color: #555555;">
                                      Tunjukkan QR Code ini saat registrasi ulang di lokasi
                                    </p>

                                    <!-- Gambar QR Code Base64 -->
                                    <img src="cid:{{qrString}}" alt="QR Code E-Ticket" width="180" height="180" style="display: block; margin: 0 auto 12px auto; border: 1px solid #e2e8f0; padding: 6px; background: #ffffff;" />

                                    <!-- String isi dari QR Code -->
                                    <p style="margin: 0; font-family: 'Courier New', Courier, monospace; font-size: 13px; font-weight: bold; color: #333333; background-color: #f1f5f9; display: inline-block; padding: 6px 12px; border-radius: 4px;">
                                      [{{qrString}}]
                                    </p>
                                  </td>
                                </tr>
                              </table>

                            </td>
                          </tr>

                          <!-- Footer -->
                          <tr>
                            <td style="background-color: #f8fafc; padding: 16px 24px; text-align: center; border-top: 1px solid #e2e8f0;">
                              <p style="margin: 0; font-size: 12px; color: #888888;">
                                Email ini dikirim secara otomatis. Mohon simpan email ini sebagai bukti pendaftaran yang sah.
                              </p>
                            </td>
                          </tr>

                        </table>

                      </td>
                    </tr>
                  </table>
                </body>
                </html>
                """;
        }
        #endregion
    }
}
