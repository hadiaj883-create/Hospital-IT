namespace HospitalManagIT.Models
{
    public class Maintenance
    {
        public int Id { get; set; }

    public string ComputerName { get; set; }

        public string Action { get; set; }

        public string Description { get; set; }

        public string Technician { get; set; }

        public DateTime Date { get; set; }
    }

}
