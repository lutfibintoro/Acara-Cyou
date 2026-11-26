using FluentResults;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using WebServer.Infrastructures.Data;
using WebServer.Infrastructures.Data.Entities;
using WebServer.Shared.Notifications.SendTransactionalNotification;

namespace WebServer.Features.Paymentso.StatusOrderById
{
    public class StatusOrderByIdBackgroundJob
    {
        private readonly ILogger<StatusOrderByIdBackgroundJob> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IEnumerable<INotificationSend> _notificationSend;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public StatusOrderByIdBackgroundJob(ILogger<StatusOrderByIdBackgroundJob> logger, IServiceScopeFactory serviceScopeFactory, IEnumerable<INotificationSend> notificationSend, IBackgroundJobClient backgroundJobClient)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
            _notificationSend = notificationSend;
            _backgroundJobClient = backgroundJobClient;
        }

        public async Task SendEmailAndUpdateStatusAsync(Guid orderId, string senderEmail, string senderName, List<(string email, string name)> receiver, string subject, string htmlContent)
        {
            INotificationSend notificationSend = _notificationSend
                .Where(ns => ns.NotificationSendChannel == NotificationSendChannel.Email)
                .First();

            NotificationSendRequest notificationSendRequest = new();
            notificationSendRequest.SenderInfo.SenderContact = senderEmail;
            notificationSendRequest.SenderInfo.SenderName = senderName;
            notificationSendRequest.ReceiverInfo = [.. receiver.Select(rc => new ReceiverContactInfo()
            {
                ReceiverContact = rc.email,
                ReceiverName = rc.name
            })];
            notificationSendRequest.Subject = subject;
            notificationSendRequest.HtmlContent = htmlContent;

            Result<NotificationSendResponse> sendResult = await notificationSend.SendMessageAsync(notificationSendRequest, default);
            if (sendResult.IsFailed)
            {
                _backgroundJobClient.Schedule<StatusOrderByIdBackgroundJob>(
                    bj => bj.DelayedSendEmailAndUpdateStatusAsync(orderId, senderEmail, senderName, receiver, subject, htmlContent),
                    TimeSpan.FromHours(2));
                return;
            }

            await using (AsyncServiceScope scope = _serviceScopeFactory.CreateAsyncScope())
            {
                IServiceProvider provider = scope.ServiceProvider;
                AcaraCyouDbContext dbContext = provider.GetService<AcaraCyouDbContext>()!;

                Order myOrder = await dbContext.Order
                    .Where(dbOrder => dbOrder.Id == orderId)
                    .FirstAsync();

                if (myOrder.IsEmailSend == true)
                    return;

                while (true)
                {
                    try
                    {
                        myOrder.IsEmailSend = true;
                        myOrder.RowVersion++;

                        await dbContext.SaveChangesAsync();
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        await Task.Delay(200);
                        await dbContext.Entry(myOrder).ReloadAsync();
                    }
                }
            }
        }

        public async Task DelayedSendEmailAndUpdateStatusAsync(Guid orderId, string senderEmail, string senderName, List<(string email, string name)> receiver, string subject, string htmlContent)
        {
            INotificationSend notificationSend = _notificationSend
                .Where(ns => ns.NotificationSendChannel == NotificationSendChannel.Email)
                .First();

            NotificationSendRequest notificationSendRequest = new();
            notificationSendRequest.SenderInfo.SenderContact = senderEmail;
            notificationSendRequest.SenderInfo.SenderName = senderName;
            notificationSendRequest.ReceiverInfo = [.. receiver.Select(rc => new ReceiverContactInfo()
            {
                ReceiverContact = rc.email,
                ReceiverName = rc.name
            })];
            notificationSendRequest.Subject = subject;
            notificationSendRequest.HtmlContent = htmlContent;

            await using (AsyncServiceScope scope = _serviceScopeFactory.CreateAsyncScope())
            {
                IServiceProvider provider = scope.ServiceProvider;
                AcaraCyouDbContext dbContext = provider.GetService<AcaraCyouDbContext>()!;

                Order myOrder = await dbContext.Order
                    .Where(dbOrder => dbOrder.Id == orderId)
                    .FirstAsync();

                if (myOrder.IsEmailSend == true)
                    return;

                Result<NotificationSendResponse> sendResult = await notificationSend.SendMessageAsync(notificationSendRequest, default);
                if (sendResult.IsFailed)
                {
                    _backgroundJobClient.Schedule<StatusOrderByIdBackgroundJob>(
                        bj => bj.DelayedSendEmailAndUpdateStatusAsync(orderId, senderEmail, senderName, receiver, subject, htmlContent),
                        TimeSpan.FromHours(2));
                    return;
                }

                while (true)
                {
                    try
                    {
                        myOrder.IsEmailSend = true;
                        myOrder.RowVersion++;

                        await dbContext.SaveChangesAsync();
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        await Task.Delay(200);
                        await dbContext.Entry(myOrder).ReloadAsync();
                    }
                }
            }
        }
    }
}