using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool BtnLedLinerDrAuto { get; }

        public bool BtnLedLinerDrCtrg { get; }

        public bool BtnLedLinerDrMan { get; }

        Task WriteSetFlutingDrAutoOn();

        Task WriteSetFlutingDrAutoOff();

        Task WriteSetFlutingDrCtrgOn();

        Task WriteSetFlutingDrCtrgOff();

        Task WriteSetLinerDrManOn();

        Task WriteSetLinerDrManOff();

        Task WriteUpArrowOn();

        Task WriteUpArrowOff();

        Task WriteDownArrowOn();

        Task WriteDownArrowOff();
    }
}
