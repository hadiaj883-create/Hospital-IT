using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    public class MaintenancesController : Controller
    {
        private readonly HospitalDbContext _context;

    public MaintenancesController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Create(string computerName)
        {
            ViewBag.ComputerName = computerName;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Maintenance model)
        {
            model.Date = DateTime.Now;

            _context.Maintenances.Add(model);
            _context.SaveChanges();

            return RedirectToAction(
                "Details",
                "Computers",
                new { id = Request.Form["ComputerId"] });
        }
    }

}
