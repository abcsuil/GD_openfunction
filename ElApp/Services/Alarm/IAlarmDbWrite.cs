using ElApp.Extensions.Alarm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services.Alarm
{
    public interface IAlarmDbWrite
    {
        void WriteAlarmDb(AlarmTextItem item);
    }
}
