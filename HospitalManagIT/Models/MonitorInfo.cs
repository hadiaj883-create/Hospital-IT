namespace HospitalManagIT.Models
{
    public class MonitorInfo
    {
        public int Id { get; set; }

    public string? ComputerName { get; set; }

        public string? MonitorName { get; set; }

        public string? Manufacturer { get; set; }

        public DateTime LastSeen { get; set; }
    }

}
