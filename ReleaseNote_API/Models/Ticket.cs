namespace ReleaseNote_API.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        public int TicketNo { get; set; }

        public string? Subject { get; set; }

        public string? Mode { get; set; }

        public string? Status { get; set; }

        public string? Description { get; set; }
    }
}
