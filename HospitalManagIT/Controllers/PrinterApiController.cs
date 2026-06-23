using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrinterApiController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public PrinterApiController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult SavePrinter([FromBody] Printer printer)
        {
            var existing = _context.Printers
                .FirstOrDefault(x =>
                    x.PrinterName == printer.PrinterName &&
                    x.ComputerName == printer.ComputerName);

            if (existing != null)
            {
                existing.DriverName = printer.DriverName;
                existing.LastSeen = DateTime.Now;

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Printer Updated"
                });
            }

            printer.LastSeen = DateTime.Now;

            _context.Printers.Add(printer);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Printer Saved"
            });
        }
    }
}