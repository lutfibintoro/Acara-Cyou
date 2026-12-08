
using FluentResults;
using MediatR;

namespace WebServer.Features.Event.AddEventFull
{
    public class AddEventFullCommand : IRequest<Result>
    {
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AfterBuyDescription { get; set; } = string.Empty;
        public bool IsRegistrationOpen { get; set; }
        public DateTime OpenRegistrationDate { get; set; }
        public DateTime CloseRegistrationDate { get; set; }
        public string BankAccountNumber { get; set; } = string.Empty;
        public string BankAccountName { get; set; } = string.Empty;
        public List<Poster>? Posters { get; set; }
    }
}
