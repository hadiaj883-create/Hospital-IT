using System.Collections.Generic;

namespace HospitalManagIT.Models
{
    public class DashboardViewModel
    {
        public int TotalComputers { get; set; }
        public int OnlineComputers { get; set; }
        public int OfflineComputers { get; set; }
        public int TotalPrinters { get; set; }

        public List<Computer> LatestComputers { get; set; } = new();
    }
}