using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace ElApp.Alarm.Converters
{
    public class BorderToClipGeometryConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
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

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
