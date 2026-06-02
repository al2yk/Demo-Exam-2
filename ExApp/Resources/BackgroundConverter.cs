using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Utilities;
using ExApp.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExApp.Resources
{
    public class BackgroundConverter : IValueConverter
    {
        public object? Convert(object? value, System.Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                if (product.Sale >= 15)
                {
                    return new SolidColorBrush(Color.Parse("#2E8B57"));
                }
                if (product.Sale == 0)
                {
                    return Brushes.LightBlue;
                }
            }
            return Brushes.Transparent;
        }

        public object? ConvertBack(object? value, System.Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
