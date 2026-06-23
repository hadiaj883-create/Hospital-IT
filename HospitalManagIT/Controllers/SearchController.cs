using HospitalManagIT.Data;
using HospitalManagIT.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    public class SearchController : Controller
    {
        private readonly HospitalDbContext _context;

    public SearchController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return View(new SearchResultViewModel());
            }

            var model = new SearchResultViewModel
            {
                Computers = _context.Computers
                    .Where(x =>
                        x.ComputerName.Contains(q) ||
                        x.IPAddress.Contains(q) ||
                        x.UserName.Contains(q))
                    .ToList(),

                Printers = _context.Printers
                    .Where(x => x.PrinterName.Contains(q))
                    .ToList(),

                Softwares = _context.Softwares
                    .Where(x => x.Name.Contains(q))
                    .ToList(),

                Users = _context.Users
                    .Where(x => x.Username.Contains(q))
                    .ToList(),

                Alerts = _context.Alerts
                    .Where(x => x.Message.Contains(q))
                    .ToList()
            };

            return View(model);
        }
    }



}
