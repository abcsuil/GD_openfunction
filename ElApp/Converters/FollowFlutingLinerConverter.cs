using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ElApp.Converters
{
    public class FollowFlutingLinerConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int? state = value as int?;
            if (state.HasValue)
            {
                switch (state)
                {
                    case 0:
                        return "错误";
                    case 1:
                        return "瓦纸";
                    case -1:
                        return "里纸";
                }
            }
            return "未连接";
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
