using HospitalManagIT.Data;
using HospitalManagIT.Hubs;
using HospitalManagIT.Models;
using HospitalManagIT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;

namespace HospitalManagIT.Controllers
{
    public class HomeController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly AlertService _alertService;

        public HomeController(
         HospitalDbContext context,
         AlertService alertService)
        {
            _context = context;
            _alertService = alertService;
        }
        public IActionResult Index()
        {
            var unreadAlerts = _context.Alerts.Count(x => !x.IsRead);
            ViewBag.UnreadAlerts = unreadAlerts;
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login", "Account");
            }

            _alertService.CheckOfflineComputers();

            var totalComputers = _context.Computers.Count();

            var onlineComputers = _context.Computers
                .Count(x => x.LastSeen >= DateTime.Now.AddMinutes(-10));

            var offlineComputers = totalComputers - onlineComputers;

            var totalPrinters = _context.Printers.Count();

            var latestComputers = _context.Computers
                .OrderByDescending(x => x.LastSeen)
                .Take(10)
                .ToList();

            var model = new DashboardViewModel
            {
                TotalComputers = totalComputers,
                OnlineComputers = onlineComputers,
                OfflineComputers = offlineComputers,
                TotalPrinters = totalPrinters,
                LatestComputers = latestComputers
            };

            ViewBag.ChartLabels = new[]
            {
            "Online",
            "Offline"
        };

            ViewBag.ChartData = new[]
            {
            onlineComputers,
            offlineComputers
        };
            ViewBag.UnreadAlerts = unreadAlerts;

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
            public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
                            HttpContext.TraceIdentifier
            });
        }
    }

}
