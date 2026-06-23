namespace HospitalManagIT.Models
{
    public class SoftwareSummary
    {
        public bool OfficeInstalled { get; set; }

    public string Antivirus { get; set; } = "Not Installed";

        public string Browser { get; set; } = "Not Installed";

        public string RemoteTool { get; set; } = "Not Installed";

        public bool HISInstalled { get; set; }
    }

}
