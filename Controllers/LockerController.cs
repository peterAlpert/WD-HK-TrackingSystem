using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LockerController : ControllerBase
    {
        private readonly Dbcontext _context;

        public LockerController(Dbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.Lockers
                .Include(l => l.Building)
                .ToList();

            return Ok(data);
        }

        [HttpGet("byBuilding/{buildingId}")]
        public IActionResult GetByBuilding(int buildingId)
        {
            var data = _context.Lockers
                .Where(l => l.BuildingId == buildingId)
                .ToList();

            return Ok(data);
        }

        [HttpPost("addLocker")]
        public IActionResult AddLocker([FromBody] Locker lockerDto)
        {
            if (lockerDto.Latitude == 0 || lockerDto.Longitude == 0)
            {
                return BadRequest("Location is required");
            } 

            var locker = new Locker
            {
                Name = lockerDto.Name,
                Floor = lockerDto.Floor,
                BuildingId = lockerDto.BuildingId,
                QrCode = string.IsNullOrEmpty(lockerDto.QrCode)
                            ? Guid.NewGuid().ToString()
                            : lockerDto.QrCode,

                // 🔥 الحل هنا
                Latitude = lockerDto.Latitude,
                Longitude = lockerDto.Longitude
            };

            _context.Lockers.Add(locker);
            _context.SaveChanges();

            return Ok(locker);
        }

        [HttpPost("scan")]
        public IActionResult ScanCheck(string qrCode, int supervisorId, string status, string? note)
        {
            var locker = _context.Lockers
                .FirstOrDefault(l => l.QrCode == qrCode);

            if (locker == null)
                return NotFound("QR غير صحيح");

            var lastCheck = _context.Checks
                .Where(c => c.Id == locker.Id)
                .OrderByDescending(c => c.Date)
                .FirstOrDefault();

            if (lastCheck != null &&
                (DateTime.Now - lastCheck.Date).TotalMinutes < 120)
            {
                return BadRequest("لسه بدري على المرور");
            }

            var check = new Check
            {
                Id = locker.Id,
                SupervisorId = supervisorId,
                Status = Enum.Parse<CheckStatus>(status),
                Note = note,
                Date = DateTime.Now
            };

            _context.Checks.Add(check);
            _context.SaveChanges();

            return Ok(new
            {
                Locker = locker.Name,
                check.Status,
                check.Date
            });
        }

        [HttpPost("fix-by-qr")]
        public IActionResult FixByQr(string qrCode, int supervisorId)
        {
            var locker = _context.Lockers
                .FirstOrDefault(l => l.QrCode == qrCode);

            if (locker == null)
                return NotFound();

            var issue = _context.Checks
                .Where(c => c.Id == locker.Id && c.Status == CheckStatus.Issue)
                .OrderByDescending(c => c.Date)
                .FirstOrDefault();

            if (issue == null)
                return BadRequest("لا يوجد مشكلة");

            var fix = new Check
            {
                Id = locker.Id,
                SupervisorId = supervisorId,
                Status = CheckStatus.Fixed,
                Date = DateTime.Now
            };

            _context.Checks.Add(fix);
            _context.SaveChanges();

            return Ok("تم حل المشكلة");
        }
    }
}
