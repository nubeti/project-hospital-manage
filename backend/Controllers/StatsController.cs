using Microsoft.AspNetCore.Mvc;
using HospitalBooking.Services;

namespace HospitalBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public StatsController(IStatsService statsService)
        {
            _statsService = statsService;
        }

        [HttpGet("/api/stats")]
        public IActionResult GetStats()
        {
            var stats = _statsService.GetDashboardStats();
            return Ok(stats);
        }
    }
}
