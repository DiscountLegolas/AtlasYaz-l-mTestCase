namespace TestCase.Server.Dtos
{
    public class CheckoutRequest
    {
        public int JourneyId { get; set; }
        public string PassengerName { get; set; } = string.Empty;
        public List<int> SeatIds { get; set; } = new();
        public string UserGender { get; set; } = "Female"; // "male" or "female"
    }
}
