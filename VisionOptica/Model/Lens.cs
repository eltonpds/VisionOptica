using SQLite;

namespace VisionOptica.Model
{
    [Table("Lens")]
    public class Lens
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(150), NotNull]
        public string Name { get; set; }
        [MaxLength(10), NotNull]
        public double Price { get; set; }
        [MaxLength(10), NotNull]
        public int EstimatedDeliveryDays { get; set; }
        public bool SunLens { get; set; }
        [MaxLength(150), NotNull]
        public string ManufacturerName { get; set; }
        [MaxLength(300)]
        public string? Observation { get; set; }

        public bool ItIsSolar { get; set; }
        public string PriceNewCurrent { get; set; }
        public string DeliveryDays { get; set; }
    }
}
