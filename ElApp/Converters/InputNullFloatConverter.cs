using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ElApp.Converters
{
    public class InputNullFloatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int digits = 0;
            bool success = int.TryParse(parameter.ToString(), out digits);
            if (success)
            {
                return Math.Round((float)value, digits).ToString() + "mm";
            }
            else
            {
                return 0 + "mm";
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
