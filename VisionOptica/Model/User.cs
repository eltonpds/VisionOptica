using SQLite;
using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    [Table("user")]
    public class User
    {
        public User()
        {

        }

        public User(int id, string name, string username, string password, ProfileEnum profile)
        {
            Id = id;
            Name = name;
            Username = username;
            Password = password;
            Profile = profile;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100), NotNull]
        public string? Name { get; set; }
        [MaxLength(50), NotNull]
        public string? Username { get; set; }
        [MaxLength(150), NotNull]
        public string? Password { get; set; }
        public ProfileEnum Profile { get; set; }
        public string ProfileString { get; set; }

    }
}