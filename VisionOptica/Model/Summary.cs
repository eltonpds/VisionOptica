using SQLite;

namespace VisionOptica.Model
{
    [Table("Summary")]
    public class Summary
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string MyProperty { get; set; }
    }
}
