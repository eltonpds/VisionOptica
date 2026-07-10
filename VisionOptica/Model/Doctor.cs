using SQLite;
using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    [Table("Doctor")]
    public class Doctor : IModificated
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(150), NotNull]
        public string Name { get; set; }
        public string? ReducedName { get; set; }
        [MaxLength(200), NotNull]
        public string Adress { get; set; }
        [MaxLength(5), NotNull]
        public string AdressNumber { get; set; }
        [MaxLength(150)]
        public string Neighberhood { get; set; }
        [MaxLength(100), NotNull]
        public string City { get; set; }
        [MaxLength(2), NotNull]
        public StateEnum State { get; set; }
        [MaxLength(200)]
        public string Complement { get; set; }
        [MaxLength(200)]
        public string ReferencePoint { get; set; }
    }
}
