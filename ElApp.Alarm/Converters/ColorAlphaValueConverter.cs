using System.Windows.Data;
using System.Windows.Media;

namespace ElApp.AlarmBar.Converters
{
    public class ColorAlphaConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color origColor = (Color)value;
            byte alpha;

            if (origColor != null && byte.TryParse(parameter.ToString(), out alpha))
                return Color.FromArgb(alpha, origColor.R, origColor.G, origColor.B);
            else
                return Colors.Black; // make errors obvious
        }


        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new System.NotImplementedException();
        }
    }
}
