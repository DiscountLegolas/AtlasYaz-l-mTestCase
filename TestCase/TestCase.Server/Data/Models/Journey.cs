namespace TestCase.Server.Data.Models
{
    public class Journey
    {
        public int Id { get; set; }
        public int From { get; set; }
        public int To { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Departure { get; set; }
        public string Provider { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }

        public Station? FromStation { get; set; }
        public Station? ToStation { get; set; }
        public ICollection<SeatCell>? SeatCells { get; set; }
    }
}
