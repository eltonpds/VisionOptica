using System.Globalization;

namespace VisionOptica.Converters
{
    public class DoubleToDecimalConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double dbl)
            {
                return dbl.ToString("F2", culture);
            }
            return value?.ToString();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string str && double.TryParse(str, NumberStyles.Any, culture, out double result))
            {
                return result;
            }
            return 0.0;
        }
    }
}
