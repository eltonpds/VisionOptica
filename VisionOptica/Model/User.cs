using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace VisionOptica.Model
{
    [Table("User")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string? Name { get; set; }
        [MaxLength(50), NotNull]
        public string? Username { get; set; }
        [MaxLength(150), NotNull]
        public string? Password { get; set; }
    }
}