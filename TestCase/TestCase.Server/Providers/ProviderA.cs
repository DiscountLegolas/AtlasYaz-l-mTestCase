using TestCase.Server.Providers.Interface;

namespace TestCase.Server.Providers
{
    public class ProviderA:IPricingProvider 
    {
        public string Name => "ProviderA";

        public decimal CalculatePrice(decimal baseFare, int passengers)
        {
            return baseFare + (passengers * 3m);
        }
    }
}
