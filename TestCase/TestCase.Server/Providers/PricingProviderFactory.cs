using TestCase.Server.Providers.Interface;

namespace TestCase.Server.Providers
{
    public class PricingProviderFactory : IPricingProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PricingProviderFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IPricingProvider GetProvider(string source)
        {
            return source switch
            {
                "ProviderA" => _serviceProvider.GetRequiredService<ProviderA>(),
                "ProviderB" => _serviceProvider.GetRequiredService<ProviderB>(),
                _ => throw new ArgumentException("Invalid provider source")
            };
        }
    }

}
