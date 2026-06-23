namespace HospitalManagIT.Models
{
    public class Alert
    {
        public int Id { get; set; }

        public string ComputerName { get; set; }

        public string AlertType { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }
    }

}
