namespace FreshDeskApi.Models
{
    public class Ticket
    {
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public int Priority { get; set; } = 1;
        public int Status { get; set; } = 2;
    }
}
