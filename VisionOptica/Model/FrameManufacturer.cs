using SQLite;

namespace VisionOptica.Model
{
    public class FrameManufacturer
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string Name { get; set; }
    }
}
