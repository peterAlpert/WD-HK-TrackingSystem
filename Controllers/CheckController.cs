using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckController : ControllerBase
    {
        public Dbcontext _context { get; }
        public CheckController(Dbcontext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public IActionResult GetAllChecks()
        {
            var data = _context.Checks
                .OrderByDescending(c => c.Date)
                .ToList();

            return Ok(data);
        }


        [HttpPost("issue")]
        public IActionResult AddIssue(Check model)
        {
            model.Status = CheckStatus.Issue;
            model.Date = DateTime.Now;

            _context.Checks.Add(model);
            _context.SaveChanges();

            return Ok(model);
        }


        [HttpPost("fix")]
        public IActionResult FixIssue(int lockerId, int supervisorId)
        {
            var lastIssue = _context.Checks
                .Where(c => c.Id == lockerId && c.Status == CheckStatus.Issue)
                .OrderByDescending(c => c.Date)
                .FirstOrDefault();

            if (lastIssue == null)
                return BadRequest("لا يوجد مشكلة مفتوحة");

            var fix = new Check
            {
                Id = lockerId,
                SupervisorId = supervisorId,
                Status = CheckStatus.Fixed,
                Date = DateTime.Now
            };

            _context.Checks.Add(fix);
            _context.SaveChanges();

            return Ok(fix);
        }


        [HttpGet("locker/{lockerId}")]
        public IActionResult GetByLocker(int lockerId)
        {
            var data = _context.Checks
                .Where(c => c.Id == lockerId)
                .OrderByDescending(c => c.Date)
                .ToList();

            return Ok(data);
        }



        [HttpPost("scan")]
        public IActionResult Scan([FromBody] ScanRequest request)
        {
            var locker = _context.Lockers.FirstOrDefault(l => l.QrCode == request.QrCode);
            if (locker == null) return NotFound(new { message = "Locker not found" });

            // لو عايز تعمل تحديث حالة أو تسجيل Scan ممكن هنا
            return Ok(new { LockerName = locker.Name, Floor = locker.Floor,
                lat = locker.Latitude,
                lng = locker.Longitude
            });
        }

        [HttpPost("saveLog")]
        public IActionResult saveLog([FromBody] SaveCheckRequest request)
        {
            var locker = _context.Lockers.FirstOrDefault(l => l.QrCode == request.QrCode);

            if (locker == null)
                return BadRequest("Locker not found");

            if (!Enum.TryParse<CheckStatus>(request.Status, true, out var status))
            {
                return BadRequest("Invalid status value");
            }

            var log = new Check
            {
                SupervisorId = request.SupervisorId,
                QrCode = request.QrCode,
                Status = status,
                Note = request.Note,
                Date = DateTime.Now
            };

            _context.Checks.Add(log);
            _context.SaveChanges();

            return Ok(log);
        }
    }
}

public class SaveCheckRequest
{
    public string QrCode { get; set; }
    public int SupervisorId { get; set; }
    public string? Status { get; set; }
    public string? Note { get; set; }
}
