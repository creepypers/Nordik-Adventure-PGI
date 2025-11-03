using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Converters;

public class StatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ProductStatus status)
        {
            return status switch
            {
                ProductStatus.Active => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                ProductStatus.OutOfStock => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                ProductStatus.Discontinued => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                ProductStatus.PendingRestock => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                _ => new SolidColorBrush(Color.FromRgb(74, 74, 74))
            };
        }
        return new SolidColorBrush(Color.FromRgb(74, 74, 74));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
