namespace TestCase.Server.Dtos
{
    public class JourneyDto
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Departure { get; set; }
        public string Provider { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
    }
}
