using HospitalManagIT.Data;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardApiController : ControllerBase
    {
        private readonly HospitalDbContext _context;

    public DashboardApiController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStats()
        {
            var total = _context.Computers.Count();

            var online = _context.Computers
                .Count(x => x.LastSeen >= DateTime.Now.AddMinutes(-10));

            var offline = total - online;

            return Ok(new
            {
                total,
                online,
                offline
            });
        }
    }

}
