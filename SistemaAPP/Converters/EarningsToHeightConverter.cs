using System.Globalization;

namespace SistemaAPP.Converters
{
    public class EarningsToHeightConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is decimal earnings && parameter is string multiplierStr)
            {
                if (decimal.TryParse(multiplierStr, out decimal multiplier))
                {
                    // Base height of 20, scaled by earnings and multiplier
                    var baseHeight = 20.0;
                    var scaledHeight = (double)(earnings * multiplier / 100) + baseHeight;
                    return Math.Max(20, Math.Min(100, scaledHeight)); // Clamp between 20 and 100
                }
            }
            return 20.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
