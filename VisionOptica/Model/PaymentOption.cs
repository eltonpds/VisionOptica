using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    public class PaymentOption
    {
        public PaymentMethodEnum EnumValue { get; set; }
        public string Description { get; set; }
        public double Value { get; set; }
        public int ServiceOrderId { get; set; }
    }
}
