using System.Globalization;

namespace VisionOptica.Converters
{
    public class BoolToBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue && parameter is string paramString)
            {
                bool.TryParse(paramString, out bool targetTargetState);
                return boolValue == targetTargetState;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string paramString)
            {
                bool.TryParse(paramString, out bool targetState);
                return targetState;
            }
            return Binding.DoNothing;
        }
    }
}
