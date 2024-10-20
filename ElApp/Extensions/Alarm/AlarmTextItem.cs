using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Extensions.Alarm
{
    public class AlarmTextItem
    {
        // Properties
        public string Number { get; set; } = default!;

        public string Date { get; set; } = default!;

        public string Time { get; set; } = default!;

        public string AlarmObject { get; set; } = default!;

        public string Msg { get; set; } = default!;


        // Ctor
        public AlarmTextItem(string number, string date, string time, string alarmObject, string msg)
        {
            Number = number;
            Date = date;
            Time = time;
            AlarmObject = alarmObject;
            Msg = msg;
        }
    }
}
