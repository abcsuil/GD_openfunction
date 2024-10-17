using ElApp.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services
{
    public interface IAlarmEfRead
    {
        List<AlarmTextItem> ReadAlarmEf(string startDate, string endDate);
    }
}
