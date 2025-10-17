namespace TestCase.Server.Data.Models
{
    public class SeatCell
    {
        public int Id { get; set; }
        public int JourneyId { get; set; }
        public int Floor { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public string No { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? GenderLock { get; set; }
        public bool IsSold { get; set; }

        public Journey? Journey { get; set; }
    }
}
