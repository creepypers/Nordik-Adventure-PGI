using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Nordik_Adventure_PGI.Converters
{
    /// <summary>
    /// Convertisseur pour transformer un booléen en couleur de statut
    /// </summary>
    public class BoolToStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isActive)
            {
                return isActive 
                    ? new SolidColorBrush(Color.FromRgb(34, 197, 94))  // Vert pour actif
                    : new SolidColorBrush(Color.FromRgb(239, 68, 68)); // Rouge pour inactif
            }
            
            return new SolidColorBrush(Color.FromRgb(156, 163, 175)); // Gris par défaut
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}