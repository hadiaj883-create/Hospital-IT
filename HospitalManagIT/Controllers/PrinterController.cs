using HospitalManagIT.Data;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    public class PrinterController : Controller
    {
        private readonly HospitalDbContext _context;

        public PrinterController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var printers = _context.Printers
                .OrderBy(x => x.PrinterName)
                .ToList();

            return View(printers);
        }
    }
}