using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Polly.CircuitBreaker;
using Polly.Wrap;
using System.Reflection;
using TestCase.Server.Controllers;
using TestCase.Server.Data;
using TestCase.Server.Middleware;
using TestCase.Server.Providers;
using TestCase.Server.Providers.Interface;

var builder = WebApplication.CreateBuilder(args);

var keepAliveConnection = new SqliteConnection("DataSource=:memory:");
keepAliveConnection.Open();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(keepAliveConnection));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<AsyncPolicyWrap>(serviceProvider =>
{
    var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
    var logger = loggerFactory.CreateLogger("CircuitBreakerPolicy");
    return CircuitAndRetryPolicy.CreatePolicy(1,3, TimeSpan.FromSeconds(30), logger);
});
builder.Services.AddHealthChecks();
builder.Services.AddScoped<ProviderA>();
builder.Services.AddScoped<ProviderB>();
builder.Services.AddScoped<IPricingProviderFactory, PricingProviderFactory>();
builder.Services.AddMemoryCache();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHealthChecks("/health");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
