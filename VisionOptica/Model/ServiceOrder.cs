using SQLite;
using System.ComponentModel.DataAnnotations;
using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    [Table("ServiceOrder")]
    public class ServiceOrder
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int OrderNumber { get; set; }
        public string ClientName { get; set; }
        public string ClientTelefone { get; set; }
        public string ClientAddress { get; set; }
        public string DoctorName { get; set; }

        public string? Observation { get; set; }
        public DateTime EmissionDate { get; set; }
        public string EmissionDateString { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }
        public double PaymentPrice { get; set; }
        public List<PaymentOption> PaymentOptions = new List<PaymentOption>();
        public double TotalPrice { get; set; }

        public string Username { get; set; }
        public List<ServiceOrderItens> ServiceOrderItens = new List<ServiceOrderItens>();

        public bool IsExcluded { get; set; } = false;
    }
}
