using Microsoft.EntityFrameworkCore;

namespace CarInspectionApp.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public string VinNumber { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int CarModelId { get; set; }
        public CarModel CarModel { get; set; }

        [Precision(5, 2)]
        public decimal EngineDisplacement { get; set; }

        public string? FuelType { get; set; }

        public string? TransmissionType { get; set; }

        public int ProductionYear { get; set; }

        public List<Appointment> Appointments { get; set; } = new();
    }
}
