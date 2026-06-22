namespace CarInspectionApp.Models
{
    public class Worker
    {
        public int WorkerId { get; set; }

        public int StationId { get; set; }
        public Station Station { get; set; }

        public string Name { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public int Salary { get; set; }

        public List<Appointment> Appointments { get; set; } = new();
    }
}
