namespace TestCase.Server.Providers.Interface
{
    public interface IPricingProviderFactory
    {
        IPricingProvider GetProvider(string source);
    }
}
