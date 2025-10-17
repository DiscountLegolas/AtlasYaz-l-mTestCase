using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Wrap;

namespace TestCase.Server.Middleware
{
    public static class CircuitAndRetryPolicy
    {
        public static AsyncPolicyWrap CreatePolicy(
            int exceptionsAllowedBeforeBreaking,
            int retryCount,
            TimeSpan durationOfBreak,
            ILogger logger)
        {
            AsyncRetryPolicy retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount,
                attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (exception, timespan, retryAttempt, context) =>
                {
                    logger.LogWarning($"Retry {retryAttempt} after {timespan.TotalSeconds}s due to: {exception.Message}");
                });
            AsyncCircuitBreakerPolicy circuitBreakerPolicy= Policy
                .Handle<Exception>()
                .CircuitBreakerAsync(
                    exceptionsAllowedBeforeBreaking,
                    durationOfBreak,
                    onBreak: (exception, breakDelay) =>
                    {
                        logger.LogError($"Circuit breaker opened for {breakDelay.TotalSeconds} seconds due to: {exception.Message}");
                    },
                    onReset: () =>
                    {
                        logger.LogInformation("Circuit breaker reset.");
                    },
                    onHalfOpen: () =>
                    {
                        logger.LogInformation("Circuit breaker is half-open. Next call is a trial.");
                    }
                );
            return Policy.WrapAsync(retryPolicy, circuitBreakerPolicy);
        }
    }
}
