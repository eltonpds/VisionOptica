using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;

namespace VisionOptica.Model.Enums
{
    public static class EnumExtensions
    {
        public static MonthEnum GetMonth(int month)
        {
            return (MonthEnum)month;
        }

        public static string DisplayName(this Enum profileEnums)
        {
            FieldInfo profileEnum = profileEnums.GetType().GetField(profileEnums.ToString());
            DescriptionAttribute atribute = profileEnum.GetCustomAttribute<DescriptionAttribute>();

            return atribute != null ? atribute.Description : profileEnums.ToString();
        }

        public static ObservableCollection<MonthOption> GetMonthOptions()
        {
            ObservableCollection<MonthOption> MonthList = new ObservableCollection<MonthOption>();

            foreach (MonthEnum item in Enum.GetValues<MonthEnum>())
            {
                var field = item.GetType().GetField(item.ToString());
                var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

                MonthList.Add(new MonthOption
                {
                    EnumValue = item,
                    Description = attribute?.Description ?? item.ToString(),
                    Value = (int)item
                });
            }

            return MonthList;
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
