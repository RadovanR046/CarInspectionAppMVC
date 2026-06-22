using static System.Collections.Specialized.BitVector32;

namespace CarInspectionApp.Models
{
    public class City
    {
        public int CityId { get; set; }
        public string Name { get; set; }

        public List<Station> Stations { get; set; } = new();
    }
}
