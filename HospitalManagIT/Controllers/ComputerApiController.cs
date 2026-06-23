using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComputerApiController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public ComputerApiController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API Working");
        }

        [HttpPost]
        public IActionResult SaveComputer([FromBody] Computer computer)
        {
            var existingComputer = _context.Computers
                .FirstOrDefault(x => x.ComputerName == computer.ComputerName);

            if (existingComputer != null)
            {
                existingComputer.IPAddress = computer.IPAddress;
                existingComputer.OperatingSystem = computer.OperatingSystem;
                existingComputer.UserName = computer.UserName;
                existingComputer.MacAddress = computer.MacAddress;
                existingComputer.Cpu = computer.Cpu;
                existingComputer.Ram = computer.Ram;
                existingComputer.LastSeen = DateTime.Now;

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Computer Updated"
                });
            }

            computer.LastSeen = DateTime.Now;

            _context.Computers.Add(computer);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Computer Saved"
            });
        }
    }
}