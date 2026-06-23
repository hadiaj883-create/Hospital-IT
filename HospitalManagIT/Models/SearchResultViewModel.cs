using System.Collections.Generic;

namespace HospitalManagIT.Models
{
    public class SearchResultViewModel
    {
        public List<Computer> Computers { get; set; }
        public List<Printer> Printers { get; set; }
        public List<Software> Softwares { get; set; }
        public List<User> Users { get; set; }
        public List<Alert> Alerts { get; set; }
    }
}
