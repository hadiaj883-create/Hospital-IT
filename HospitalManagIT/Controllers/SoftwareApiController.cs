using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftwareApiController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public SoftwareApiController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult SaveSoftware([FromBody] Software software)
        {
            if (software == null)
                return BadRequest();

            var existing = _context.Softwares
                .FirstOrDefault(x =>
                    x.ComputerName == software.ComputerName &&
                    x.Name == software.Name);

            if (existing != null)
            {
                existing.Version = software.Version;
                existing.Category = software.Category;

                _context.SaveChanges();

                return Ok();
            }

            _context.Softwares.Add(software);
            _context.SaveChanges();

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Softwares.ToList());
        }
    }
}