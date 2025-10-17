namespace TestCase.Server.Dtos
{
    public class CheckoutResult
    {
        public List<int> Seats { get; set; } = new();
        public string Provider { get; set; } = "";
        public decimal TotalPrice { get; set; }
    }
}
