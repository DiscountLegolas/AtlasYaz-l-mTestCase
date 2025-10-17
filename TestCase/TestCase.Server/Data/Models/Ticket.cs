namespace TestCase.Server.Data.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Pnr { get; set; } = string.Empty;
        public int JourneyId { get; set; }
        public string SeatNo { get; set; } = string.Empty;
        public string PassengerName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public Journey? Journey { get; set; }
    }
}
