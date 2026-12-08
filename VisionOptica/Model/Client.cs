using SQLite;

namespace VisionOptica.Model
{
    [Table("Client")]
    public class Client
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(250), NotNull]
        public string Name { get; set; }
        [MaxLength(50)]
        public string? Telefon { get; set; }
        [MaxLength(250), NotNull]
        public string Adress { get; set; }
    }
}
