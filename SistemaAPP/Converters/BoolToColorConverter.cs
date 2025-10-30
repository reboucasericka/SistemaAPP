using System.Globalization;

namespace SistemaAPP.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                var colors = parameter?.ToString()?.Split('|');
                if (colors?.Length == 2)
                {
                    return boolValue ? colors[0] : colors[1];
                }
                return boolValue ? "#C97D5D" : "#999999";
            }
            return "#999999";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
