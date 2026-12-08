using System.Text;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WebServer.Infrastructures.Data;
using WebServer.Infrastructures.ResultError;

namespace WebServer.Features.Event.AddEventFull
{
    public class AddEventFullCommandHandler : IRequestHandler<AddEventFullCommand, Result>
    {
        private readonly ILogger<AddEventFullCommandHandler> _logger;
        private readonly AcaraCyouDbContext _dbContext;

        public AddEventFullCommandHandler(ILogger<AddEventFullCommandHandler> logger, AcaraCyouDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<Result> Handle(AddEventFullCommand request, CancellationToken cancellationToken)
        {
            bool userExists = await _dbContext.AcaraCyouUser
                .AnyAsync(user => user.Id == request.UserId, cancellationToken);

            if (!userExists)
            {
                NotFoundError<string> resultError = new("userId", $"{request.UserId}", null, FluentValidation.Severity.Error);
                return Result.Fail(resultError);
            }

            Base64DescriptionToSrting(request);

            List<Infrastructures.Data.Entities.Poster> posters = request.Posters?.Select(poster => new Infrastructures.Data.Entities.Poster
            {
                FullPathUrl = poster.FullPathUrl,
                MimeType = poster.MimeType,
                ByteLength = poster.ByteLength
            }).ToList() ?? [];

            Infrastructures.Data.Entities.Event myEvent = new()
            {
                AcaraCyouUserId = request.UserId,
                Title = request.Title,
                Description = request.Description,
                AfterBuyDescription = request.AfterBuyDescription,
                IsRegistrationOpen = request.IsRegistrationOpen,
                OpenRegistrationDate = request.OpenRegistrationDate,
                CloseRegistrationDate = request.CloseRegistrationDate,
                BankAccountNumber = request.BankAccountNumber,
                BankAccountName = request.BankAccountName,
                Posters = posters
            };

            _dbContext.Event.Add(myEvent);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }

        #region description decode
        private static void Base64DescriptionToSrting(AddEventFullCommand request)
        {
            byte[] byteTeks = Convert.FromBase64String(request.Description);
            request.Description = Encoding.UTF8.GetString(byteTeks);

            byteTeks = Convert.FromBase64String(request.AfterBuyDescription);
            request.AfterBuyDescription = Encoding.UTF8.GetString(byteTeks);
        }
        #endregion
    }
}
