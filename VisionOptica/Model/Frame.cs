using SQLite;

namespace VisionOptica.Model
{
    [Table("Frame")]
    public class Frame
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Code { get; set; }
        [MaxLength(150)]
        public string Name { get; set; }
        public double Price { get; set; }
        public bool SunFrame { get; set; }
        public bool Polarized { get; set; }
        public string PriceNewCurrent { get; set; }
        [MaxLength(150)]
        public string ManufacturerName { get; set; }
    }
}
