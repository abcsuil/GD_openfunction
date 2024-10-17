using System.Windows.Data;
using System.Windows.Media;
using System.Windows;

namespace ElApp.AlarmBar.Converters
{
    public class BorderToClipGeometryConverter : IMultiValueConverter
    {
        public object Convert(object[] values, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            // Always test MultiValueConverter inputs for non-null
            // (to avoid crash bugs for views in the designer)
            if (values[0] is double && values[1] is double && values[2] is CornerRadius && values[3] is Thickness)
            {
                double width = (double)values[0];
                double height = (double)values[1];

                if (width > 0 && height > 0)
                {
                    double radius = ((CornerRadius)values[2]).TopLeft;
                    Thickness border = (Thickness)values[3];
                    width -= (border.Left + border.Right);
                    height -= (border.Top + border.Bottom);

                    return new RectangleGeometry(new Rect(0, 0, width, height), radius, radius);
                }
            }

            return null;
        }


        public object[] ConvertBack(object value, System.Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new System.NotImplementedException();
        }
    }
}
