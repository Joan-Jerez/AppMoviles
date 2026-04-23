using System.Globalization;
using Microsoft.Maui.Controls;

namespace AppMoviles.Converters
{
    /// <summary>
    /// Verifica si un string está vacío
    /// </summary>
    public class IsEmptyStringConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                return string.IsNullOrWhiteSpace(str);
            }
            return true;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}