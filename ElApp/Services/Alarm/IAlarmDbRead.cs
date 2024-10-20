using ElApp.Extensions.Alarm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services.Alarm
{
    public interface IAlarmDbRead
    {
        List<AlarmTextItem> ReadAlarmDb(string startDate, string endDate);
    }
}
