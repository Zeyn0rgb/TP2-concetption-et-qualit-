using System.Globalization;
using System.Windows.Data;

namespace Taxiturne.Utils.Converters
{
    public class BooleanToOuiNonConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? "Oui" : "Non";
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is string texte) && texte == "Oui";
        }
    }
}

