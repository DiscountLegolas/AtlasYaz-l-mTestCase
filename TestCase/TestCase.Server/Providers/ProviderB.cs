using TestCase.Server.Providers.Interface;

namespace TestCase.Server.Providers
{
    public class ProviderB : IPricingProvider
    {
        public string Name => "Provider B";

        public decimal CalculatePrice(decimal baseFare, int passengers)
        {
            decimal total = baseFare + (passengers * 4m);

            // 10% discount for groups of 5 or more
            if (passengers >= 5)
                total *= 0.9m;

            return total;
        }
    }
}
