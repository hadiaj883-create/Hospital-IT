using HospitalManagIT.Data;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagIT.Controllers
{
    public class AlertsController : Controller
    {
        private readonly HospitalDbContext _context;

        public AlertsController(HospitalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var alerts = _context.Alerts
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return View(alerts);
        }

        public IActionResult MarkAsRead(int id)
        {
            var alert = _context.Alerts.Find(id);

            if (alert != null)
            {
                alert.IsRead = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}