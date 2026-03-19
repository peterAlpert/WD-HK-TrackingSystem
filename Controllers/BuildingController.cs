using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingController : ControllerBase
    {
        private readonly Dbcontext _context;

        public BuildingController(Dbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Buildings.ToList());
        }

        [HttpPost]
        public IActionResult Add(Building model)
        {
            _context.Buildings.Add(model);
            _context.SaveChanges();

            return Ok(model);
        }
    }
}
