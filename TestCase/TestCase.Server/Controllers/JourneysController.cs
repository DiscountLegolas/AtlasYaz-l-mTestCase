using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Polly.Wrap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestCase.Server.Data;
using TestCase.Server.Data.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TestCase.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JourneysController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<JourneysController> _logger;
        private readonly AsyncPolicyWrap _policy;
        public JourneysController(AppDbContext context,IMemoryCache cache,ILogger<JourneysController> logger, AsyncPolicyWrap policy)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
            _policy = policy;
        }

        // GET: api/Journeys
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dtos.JourneyDto>>> GetJourneys([FromQuery] string from, [FromQuery] string to)
        {
            return await _policy.ExecuteAsync<ActionResult>(async () =>
            {
                string cacheKey = $"journeys_{from}_{to}";

                // 🔹 1. Cache kontrolü
                if (_cache.TryGetValue(cacheKey, out IEnumerable<Dtos.JourneyDto> cachedJourneys))
                {
                    _logger.LogInformation("Cache'te Bulundu");
                    return Ok(cachedJourneys);
                }
                _logger.LogInformation("Cache'te Bulunamadı db de aranıyor.");
                var journeys = await _context.Journeys.Include(x => x.FromStation).Include(x => x.ToStation).ToListAsync();
                if (!string.IsNullOrWhiteSpace(from))
                    journeys = journeys.Where(j => j.FromStation.City == from).ToList();

                if (!string.IsNullOrWhiteSpace(to))
                    journeys = journeys.Where(j => j.ToStation.City == to).ToList();
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
                };
                _cache.Set(cacheKey, journeys, cacheOptions);
                List< Dtos.JourneyDto > dtoJourneys = journeys.Where(x=> (x.Date + x.Departure)>DateTime.Now).Select(j => new Dtos.JourneyDto
                {
                    Id = j.Id,
                    From = j.FromStation.Name,
                    To = j.ToStation.Name,
                    Date = j.Date,
                    Departure = j.Departure,
                    Provider = j.Provider,
                    BasePrice = j.BasePrice
                }).ToList();
                return Ok(dtoJourneys);
            });
        }

        // GET: api/Journeys/5/seats
        [HttpGet("{id}/seats")]
        public async Task<ActionResult> GetJourneySeats(int id)
        {
            return await _policy.ExecuteAsync<ActionResult>(async () =>
            {
                var journey = await _context.Journeys
                .Include(j => j.SeatCells)
                .FirstOrDefaultAsync(j => j.Id == id);
                if (journey == null)
                {
                    _logger.LogInformation("Yolculuk bulunamadı");
                    return NotFound();
                }
                var seatCells = journey.SeatCells ?? new List<SeatCell>();
                var distinctFloors = seatCells.Select(s => s.Floor).Distinct().Count();
                var deckType = distinctFloors > 1 ? "double" : "single";
                var seatcellsdto = seatCells.Select(s => new
                {
                    s.Id,
                    s.Floor,
                    s.Row,
                    s.Col,
                    s.No,
                    s.Type,
                    s.GenderLock,
                    s.IsSold
                }).ToList();
                return Ok(new
                {
                    deckType,
                    seats = seatcellsdto
                });
            });
            
        }

        // PUT: api/Journeys/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutJourney(int id, Journey journey)
        {
            if (id != journey.Id)
            {
                return BadRequest();
            }

            _context.Entry(journey).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JourneyExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Journeys
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Journey>> PostJourney(Journey journey)
        {
            _context.Journeys.Add(journey);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetJourney", new { id = journey.Id }, journey);
        }

        // DELETE: api/Journeys/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJourney(int id)
        {
            var journey = await _context.Journeys.FindAsync(id);
            if (journey == null)
            {
                return NotFound();
            }

            _context.Journeys.Remove(journey);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool JourneyExists(int id)
        {
            return _context.Journeys.Any(e => e.Id == id);
        }
    }
}
