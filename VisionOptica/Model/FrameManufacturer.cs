using SQLite;

namespace VisionOptica.Model
{
    [Table("FrameManufacturer")]
    public class FrameManufacturer
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string Name { get; set; }
    }
}
