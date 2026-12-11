using System.ComponentModel;
using System.Reflection;

namespace VisionOptica.Model.Enums
{
    public static class EnumExtensions
    {
        public static string DisplayName(this Enum profileEnums)
        {
            FieldInfo profileEnum = profileEnums.GetType().GetField(profileEnums.ToString());
            DescriptionAttribute atribute = profileEnum.GetCustomAttribute<DescriptionAttribute>();

            return atribute != null ? atribute.Description : profileEnums.ToString();
        }

        public static List<PaymentOption> GetPaymentOptions()
        {
            List<PaymentOption> AvailablePayments = new List<PaymentOption>();

            foreach (PaymentMethodEnum item in Enum.GetValues<PaymentMethodEnum>())
            {
                var field = item.GetType().GetField(item.ToString());
                var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

                AvailablePayments.Add(new PaymentOption
                {
                    EnumValue = item,
                    Description = attribute?.Description ?? item.ToString()
                });
            }

            return AvailablePayments;
        }
    }
}
