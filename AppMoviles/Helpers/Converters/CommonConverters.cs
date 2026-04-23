using System.Globalization;
using Microsoft.Maui.Controls;

namespace AppMoviles.Helpers.Converters
{
    /// <summary>
    /// Invierte un valor booleano
    /// </summary>
    public class InvertedBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is bool boolValue ? !boolValue : true;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is bool boolValue ? !boolValue : true;
        }
    }

    /// <summary>
    /// Verifica si un string no está vacío
    /// </summary>
    public class IsNotEmptyStringConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is string str && !string.IsNullOrWhiteSpace(str);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Verifica si un objeto no es nulo
    /// </summary>
    public class IsNotNullConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value != null;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Determina el color del botón de tab
    /// </summary>
    public class TabButtonColorConverter : IValueConverter
    {
        private const string ActiveColor = "#FF9500";
        private const string InactiveColor = "#444444";

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string currentTab && parameter is string tabName)
            {
                return currentTab.Equals(tabName, StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(ActiveColor)
                    : Color.FromArgb(InactiveColor);
            }
            return Color.FromArgb(InactiveColor);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
