using System.ComponentModel.DataAnnotations;
using FastEndpoints;

namespace WebServer.Features.Event.AddEventFull
{
    public class AddEventFullRequest
    {
        [Required, FromBody]
        public Body Body { get; set; } = null!;
    }

    public class Body
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string AfterBuyDescription { get; set; } = string.Empty;
        [Required]
        public bool IsRegistrationOpen { get; set; }
        [Required]
        public DateTime OpenRegistrationDate { get; set; }
        [Required]
        public DateTime CloseRegistrationDate { get; set; }
        public string BankAccountNumber { get; set; } = string.Empty;
        public string BankAccountName { get; set; } = string.Empty;
        public List<Poster>? Posters { get; set; }
    }

    public class Poster
    {
        [Required]
        public string FullPathUrl { get; set; } = string.Empty;
        [Required]
        public string MimeType { get; set; } = string.Empty;
        [Required]
        public ulong ByteLength { get; set; }
    }
}