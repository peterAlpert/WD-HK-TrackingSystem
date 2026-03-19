using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Dbcontext _context;

        public AuthController(Dbcontext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(string name)
        {
            var user = _context.Users.FirstOrDefault(u => u.Name == name);

            if (user == null)
                return Unauthorized("User not found");

            return Ok(user);
        }
    }
}
