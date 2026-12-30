using SQLite;

namespace VisionOptica.Model
{
    [Table("User")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string Name { get; set; }
        [MaxLength(50), NotNull]
        public string Username { get; set; }
        [MaxLength(256), NotNull]
        public string Password { get; set; }
        [MaxLength(50)]
        public string Telefon { get; set; }
    }
}