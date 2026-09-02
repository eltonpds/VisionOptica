using SQLite;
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
        public string DoctorName { get; set; }
        public string FrameName { get; set; }
        public double FramePrice { get; set; }
        public string LensName { get; set; }
        public double LensPrice { get; set; }

        public string Observation { get; set; }

        public double NearLeftEyeSphere { get; set; }
        public double NearLeftEyeCylinder { get; set; }
        public double NearLeftEyeAxis { get; set; }
        public double NearLeftEyeNonPapilarDistance { get; set; }
        public double NearLeftEyeHeight { get; set; }
        public double FarLeftEyeSphere { get; set; }
        public double FarLeftEyeCylinder { get; set; }
        public double FarLeftEyeAxis { get; set; }
        public double FarLeftEyeNonPapilarDistance { get; set; }
        public double FarLeftEyeHeight { get; set; }
        public double NearRightEyeSphere { get; set; }
        public double NearRightEyeCylinder { get; set; }
        public double NearRightEyeAxis { get; set; }
        public double NearRightEyeNonPapilarDistance { get; set; }
        public double NearRightEyeHeight { get; set; }
        public double FarRightEyeSphere { get; set; }
        public double FarRightEyeCylinder { get; set; }
        public double FarRightEyeAxis { get; set; }
        public double FarRightEyeNonPapilarDistance { get; set; }
        public double FarRightEyeHeight { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }
        public double PaymentPrice { get; set; }

        public double TotalPrice { get; set; }


    }
}
