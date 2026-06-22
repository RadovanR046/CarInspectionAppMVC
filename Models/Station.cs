namespace CarInspectionApp.Models
{
    public class Station
    {
        public int StationId { get; set; }

        public int AdminId { get; set; }
        public Admin Admin { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public string Address { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public string WorkingDays { get; set; }

        public List<Worker> Workers { get; set; } = new();

        public List<TimeSlot> TimeSlots { get; set; } = new();
    }
}
