using SQLite;

namespace VisionOptica.Model
{
    public class Frame
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(150), NotNull]
        public string Name { get; set; }
    }
}
