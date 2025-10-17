using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Polly.Wrap;
using System;
using TestCase.Server.Data;
using TestCase.Server.Dtos;
using TestCase.Server.Providers.Interface;

namespace TestCase.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly IPricingProviderFactory _factory;
        private readonly AsyncPolicyWrap _policy;
        private readonly AppDbContext _context;
        private readonly ILogger<TicketsController> _logger;
        public TicketsController(AppDbContext context, ILogger<TicketsController> logger, IPricingProviderFactory factory, AsyncPolicyWrap policy)
        {
            _factory = factory;
            _policy = policy;
            _context = context;
            _logger = logger;
        }
        [HttpPost("checkout")]
        public IActionResult Checkout([FromBody] CheckoutRequest request)
        {
            // 1. Max 4 seats
            if (request.SeatIds.Count > 4)
                return BadRequest("Max 4 seats allowed per purchase.");
            var journey = _context.Journeys.First(j => j.Id == request.JourneyId);
            var provider = _factory.GetProvider(journey.Provider);
            var seats = request.SeatIds;
            var seatsToReserve = new List<int>();

            var basePrice = journey?.BasePrice ?? 0m;
            if (basePrice == 0)
                return BadRequest("Yolculuk Bulunamadı");

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    foreach (var seatId in seats)
                    {
                        var seat = _context.SeatCells.AsNoTracking().FirstOrDefault(s => s.Id == seatId);
                        if (seat == null)
                            return BadRequest();

                        if (!string.IsNullOrEmpty(seat.GenderLock) && seat.GenderLock != request.UserGender)
                            return BadRequest($"Seat {seatId} is restricted to {seat.GenderLock}.");

                        bool isReserved = _context.SeatCells
                            .AsNoTracking()
                            .Any(r => r.Id == seatId && r.JourneyId == request.JourneyId&&r.IsSold);

                        if (isReserved)
                            return Conflict();

                        seatsToReserve.Add(seatId);
                    }

                    bool paymentSuccess = new Random().Next(1, 101) <= 90;
                    if (!paymentSuccess)
                        return StatusCode(402, "Payment Required");

                    foreach (var seatId in seatsToReserve)
                    {
                        var seat = _context.SeatCells.First(s => s.Id == seatId);

                        seat.IsSold = true;
                        _context.Tickets.Add(new Data.Models.Ticket() { Pnr = GeneratePNR(), JourneyId = request.JourneyId, SeatNo = seat.No, PassengerName = request.PassengerName, Gender = request.UserGender, CreatedAt = DateTime.Now });
                    }

                    _context.SaveChanges();

                    dbContextTransaction.Commit();

                    return Ok(new CheckoutResult
                    {
                        Seats = seatsToReserve,
                        Provider = journey.Provider,
                        TotalPrice = provider.CalculatePrice(basePrice, seatsToReserve.Count)
                    });
                }
                catch
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }
        private string GeneratePNR(int length = 6)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
