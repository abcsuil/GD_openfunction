using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ElApp.Converters
{
    public class BooleanToBrushRGConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool? state = value as bool?;

            if (null == state) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a8e706"));

            if (true == state) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fe2512"));

            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a8e706"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return default!;
        }
    }
}
