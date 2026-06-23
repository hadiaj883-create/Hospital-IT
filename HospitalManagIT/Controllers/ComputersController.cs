using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagIT.Controllers
{
    public class ComputersController : Controller
    {
        private readonly HospitalDbContext _context;

    public ComputersController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login", "Account");
            }

            var query = _context.Computers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.ComputerName.Contains(search) ||
                    x.IPAddress.Contains(search) ||
                    x.UserName.Contains(search));
            }

            var computers = query
                .OrderByDescending(x => x.LastSeen)
                .AsNoTracking()
                .ToList();

            ViewBag.Search = search;

            return View(computers);
        }

        public IActionResult Details(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login", "Account");
            }

            var computer = _context.Computers
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id);

            if (computer == null)
                return NotFound();

            ViewBag.Software = _context.Softwares
      .Where(x => x.ComputerName == computer.ComputerName)
      .Where(x =>
          x.Name.Contains("Office") ||
          x.Name.Contains("Edge") ||
          x.Name.Contains("Chrome") ||
          x.Name.Contains("Firefox") ||
          x.Name.Contains("Padvish") ||
          x.Name.Contains("TeamViewer"))
      .AsNoTracking()
      .ToList();

            ViewBag.Printers = _context.Printers
                .Where(x => x.ComputerName == computer.ComputerName)
                .AsNoTracking()
                .ToList();

            ViewBag.Monitors = _context.Monitors
                .Where(x => x.ComputerName == computer.ComputerName)
                .AsNoTracking()
                .ToList();

            ViewBag.Maintenances = _context.Maintenances
                .Where(x => x.ComputerName == computer.ComputerName)
                .OrderByDescending(x => x.Date)
                .AsNoTracking()
                .ToList();

            return View(computer);
        }
    }


}
