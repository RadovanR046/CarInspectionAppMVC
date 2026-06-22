using static System.Collections.Specialized.BitVector32;

namespace CarInspectionApp.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        public string? Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }
        public string? PhoneNumber { get; set; }

        public List<Station> Stations { get; set; } = new();
    }
}
