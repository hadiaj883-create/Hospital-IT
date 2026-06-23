namespace HospitalManagIT.Models
{
    public class Computer
    {
        public int Id { get; set; }

        public string? ComputerName { get; set; }

        public string? IPAddress { get; set; }

        public string? OperatingSystem { get; set; }

        public string? UserName { get; set; }

        public string? MacAddress { get; set; }

        public string? Cpu { get; set; }

        public string? Ram { get; set; }

        public DateTime LastSeen { get; set; }
        public DateTime? PurchaseDate { get; set; }

        public DateTime? WarrantyExpireDate { get; set; }

        public string? Vendor { get; set; }

        public string? SerialNumber { get; set; }

        public decimal? Price { get; set; }

    }
}