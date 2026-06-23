namespace HospitalManagIT.Models
{
    public class Printer
    {
        public int Id { get; set; }

        public string? PrinterName { get; set; }

        public string? DriverName { get; set; }

        public string? ComputerName { get; set; }

        public DateTime LastSeen { get; set; }
    }
}