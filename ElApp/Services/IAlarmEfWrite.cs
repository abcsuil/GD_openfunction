using ElApp.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services
{
    public interface IAlarmEfWrite
    {
        void WriteAlarmEf(AlarmTextItem item);
    }
}
