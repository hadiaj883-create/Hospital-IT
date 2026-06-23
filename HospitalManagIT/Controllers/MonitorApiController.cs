using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonitorApiController : ControllerBase
    {
        private readonly HospitalDbContext _context;

    public MonitorApiController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult SaveMonitor([FromBody] MonitorInfo monitor)
        {
            var existing = _context.Monitors
                .FirstOrDefault(x =>
                    x.ComputerName == monitor.ComputerName &&
                    x.MonitorName == monitor.MonitorName);

            if (existing != null)
            {
                existing.LastSeen = DateTime.Now;
                _context.SaveChanges();

                return Ok(new { message = "Monitor Updated" });
            }

            monitor.LastSeen = DateTime.Now;

            _context.Monitors.Add(monitor);
            _context.SaveChanges();

            return Ok(new { message = "Monitor Saved" });
        }
    }

}
