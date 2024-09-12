using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ElApp.Alarm.Converters
{
    public class ColorAlphaConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Color originColor = (Color)value;
            byte alpha;

            if (originColor != null && byte.TryParse(parameter.ToString(), out alpha))
                return Color.FromArgb(alpha, originColor.R, originColor.G, originColor.B);
            else
                return Colors.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
