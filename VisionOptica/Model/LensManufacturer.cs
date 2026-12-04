using SQLite;

namespace VisionOptica.Model
{
    [Table("LensManufacturer")]
    public class LensManufacturer
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string Name { get; set; }
    }
}
