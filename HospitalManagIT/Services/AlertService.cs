using HospitalManagIT.Data;
using HospitalManagIT.Models;

namespace HospitalManagIT.Services
{
    public class AlertService
    {
        private readonly HospitalDbContext _context;

    public AlertService(HospitalDbContext context)
        {
            _context = context;
        }

        public void CheckOfflineComputers()
        {
            var offlineComputers = _context.Computers
                .Where(x => x.LastSeen < DateTime.Now.AddMinutes(-10))
                .ToList();

            foreach (var pc in offlineComputers)
            {
                bool exists = _context.Alerts.Any(a =>
                    a.ComputerName == pc.ComputerName &&
                    a.AlertType == "Offline" &&
                    !a.IsRead);

                if (!exists)
                {
                    _context.Alerts.Add(new Alert
                    {
                        ComputerName = pc.ComputerName,
                        AlertType = "Offline",
                        Message = $"{pc.ComputerName} is Offline",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    });
                }
            }

            _context.SaveChanges();
        }
    }

}
