using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WD_HK_TrackingSystem.Models;

namespace WD_HK_TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        public Dbcontext _context { get; }
        public ValuesController(Dbcontext dbcontext)
        {
            _context = dbcontext;
        }

    }
}
