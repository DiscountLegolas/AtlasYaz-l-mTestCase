namespace TestCase.Server.Providers.Interface
{
    public interface IPricingProvider
    {
        decimal CalculatePrice(decimal baseFare, int passengers);
        string Name { get; }
    }
}
