using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        public Dbcontext _context { get; }
        public DashboardController(Dbcontext dbcontext)
        {
            _context = dbcontext;
        }

        [HttpGet("last-checks")]
        public IActionResult GetLastChecks()
        {
            var data = _context.Lockers
                .Select(l => new
                {
                    Locker = l.Name,
                    LastCheck = _context.Checks
                        .Where(c => c.Id == l.Id)
                        .OrderByDescending(c => c.Date)
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(data);
        }

        [HttpGet("open-issues")]
        public IActionResult GetOpenIssues()
        {
            var issues = _context.Checks
                .Where(c => c.Status == CheckStatus.Issue)
                .ToList();

            return Ok(issues);
        }

    }
}
