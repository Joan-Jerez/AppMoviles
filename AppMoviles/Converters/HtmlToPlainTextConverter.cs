using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls;

namespace AppMoviles.Converters
{
    /// <summary>
    /// Convierte HTML a texto plano
    /// </summary>
    public class HtmlToPlainTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string html)
            {
                // Eliminar tags HTML
                string plainText = Regex.Replace(html, "<[^>]*>", string.Empty);
                // Decodificar entidades HTML comunes
                plainText = System.Net.WebUtility.HtmlDecode(plainText);
                return plainText;
            }
            return string.Empty;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}