namespace ReleaseNote_API.Models
{
    public class CCFViewModel
    {
        public int Id { get; set; }

        public decimal CCFNo { get; set; }

        public string? Subject { get; set; }

        public string? Status { get; set; }

        public int TicketId { get; set; }

        public string? TicketSubject { get; set; }

        public string? ClientName { get; set; }

        public string? ChangeDetails { get; set; }
    }
}
