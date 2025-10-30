using System.Globalization;

namespace SistemaAPP.Converters
{
    public class BoolToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                var texts = parameter?.ToString()?.Split('|');
                if (texts?.Length == 2)
                {
                    return boolValue ? texts[0] : texts[1];
                }
                return boolValue ? "Sim" : "Não";
            }
            return "Não";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
