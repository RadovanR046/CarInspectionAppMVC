namespace CarInspectionApp.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string? Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string? PhoneNumber { get; set; }

        public List<Vehicle> Vehicles { get; set; } = new();
    }
}
