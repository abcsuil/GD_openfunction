using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Extensions.Alarm
{
    public class AlarmConfigItem
    {
        // Properties
        public Func<bool> Condition { get; set; } = default!;

        public string Number { get; set; } = default!;

        public string AlarmObject { get; set; } = default!;

        public string Msg { get; set; } = default!;

        // Ctor
        public AlarmConfigItem(Func<bool> condition, string number, string alarmObject, string msg)
        {
            Condition = condition;
            Number = number;
            AlarmObject = alarmObject;
            Msg = msg;
        }
    }
}
