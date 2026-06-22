namespace CarInspectionApp.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }

        public int TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; }

        public int WorkerId { get; set; }
        public Worker Worker { get; set; }

        public string Status { get; set; }

        public string? Note { get; set; }
    }
}
