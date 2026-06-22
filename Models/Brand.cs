namespace CarInspectionApp.Models
{
    public class Brand
    {
        public int BrandId { get; set; }

        public string BrandName { get; set; }

        public List<CarModel> Models { get; set; } = new();
    }
}
