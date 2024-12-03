using System;
using System.Globalization;
using System.Windows.Data;

namespace ElApp.Converters
{
    public class InputNullFloatSecConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int digits = 0;
            bool success = int.TryParse(parameter.ToString(), out digits);
            if (success)
            {
                return Math.Round((float)value, digits).ToString() + "s";
            }
            else
            {
                return 0 + "s";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(value.ToString()))
            {
                return 0;
            }
            return value;
        }
    }
}
