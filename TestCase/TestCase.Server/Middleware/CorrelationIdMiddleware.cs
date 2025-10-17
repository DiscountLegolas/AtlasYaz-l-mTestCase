namespace TestCase.Server.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationIdMiddleware> _logger;
        private const string CorrelationIdHeaderName = "X-Correlation-ID";

        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1. Gelen header'dan Correlation ID'yi al veya yeni bir tane oluştur.
            var correlationId = GetOrGenerateCorrelationId(context);

            // 2. ILogger için bir kapsam (scope) başlat.
            // Bu using bloğu içindeki tüm log'lara "CorrelationId" alanı eklenecek.
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            }))
            {
                try
                {
                    // 3. Giden yanıta (response) da bu header'ı ekle.
                    context.Response.OnStarting(() =>
                    {
                        if (!context.Response.Headers.ContainsKey(CorrelationIdHeaderName))
                        {
                            context.Response.Headers.Add(CorrelationIdHeaderName, correlationId);
                        }
                        return Task.CompletedTask;
                    });

                    // Bir sonraki middleware'e geç.
                    await _next(context);
                }
                finally
                {
                    // Kapsam burada otomatik olarak sonlanacak.
                }
            }
        }

        private string GetOrGenerateCorrelationId(HttpContext context)
        {
            // Gelen istek header'ında ID var mı diye kontrol et.
            if (context.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var correlationIdValues) && correlationIdValues.Any())
            {
                return correlationIdValues.First();
            }

            // Yoksa yeni bir tane oluştur.
            return Guid.NewGuid().ToString();
        }
    }
}
