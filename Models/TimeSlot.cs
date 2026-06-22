namespace CarInspectionApp.Models
{
    public class TimeSlot
    {
        public int TimeSlotId { get; set; }

        public int StationId { get; set; }
        public Station Station { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan Time { get; set; }

        public string? Status { get; set; }

        public Appointment? Appointment { get; set; }
    }
}
