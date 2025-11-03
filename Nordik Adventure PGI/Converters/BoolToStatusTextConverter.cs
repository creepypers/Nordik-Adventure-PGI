using System;
using System.Globalization;
using System.Windows.Data;

namespace Nordik_Adventure_PGI.Converters
{
    /// <summary>
    /// Convertisseur pour transformer un booléen en texte de statut
    /// </summary>
    public class BoolToStatusTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isActive)
            {
                return isActive ? "Actif" : "Inactif";
            }
            
            return "Inconnu";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text)
            {
                return text.Equals("Actif", StringComparison.OrdinalIgnoreCase);
            }
            
            return false;
        }
    }
}