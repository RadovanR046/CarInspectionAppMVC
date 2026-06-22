namespace CarInspectionApp.Models
{
    public class CarModel
    {
        public int CarModelId { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        public string ModelName { get; set; }

        public List<Vehicle> Vehicles { get; set; } = new();
    }
}
