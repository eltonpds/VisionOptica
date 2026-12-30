using SQLite;
using System.ComponentModel.DataAnnotations.Schema;
using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    [SQLite.Table("ServiceOrder")]
    public class ServiceOrder
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int OrderNumber { get; set; }
        [NotMapped]
        public string ClientName { get; set; }
        public string ReducedClientName { get; set; }
        public string ClientTelefone { get; set; }
        public string ClientAddress { get; set; }
        public string DoctorName { get; set; }
        [NotMapped]
        public string ReducedDoctorName { get; set; }

        public string? Observation { get; set; }
        public DateTime EmissionDate { get; set; }
        [NotMapped]
        public string EmissionDateString { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }
        public double PaymentPrice { get; set; }
        public List<PaymentOption> PaymentOptions = new List<PaymentOption>();
        public double TotalPrice { get; set; }
        public double DiscountPrice { get; set; } = 0;
        public string Username { get; set; }
        public string UserTelefon { get; set; }
        public List<ServiceOrderItens> ServiceOrderItens = new List<ServiceOrderItens>();

        public bool IsExcluded { get; set; } = false;
    }
}
