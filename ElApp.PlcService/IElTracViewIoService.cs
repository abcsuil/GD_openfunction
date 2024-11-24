using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool BtnLedDrAuto { get; }

        public bool BtnLedDrCtrg { get; }

        public bool BtnLedDrMan { get; }

        public float FlutingValue { get; }

        public float LinerValue { get; }

        Task WriteSetDrAutoOn();

        Task WriteSetDrAutoOff();

        Task WriteSetDrCtrgOn();

        Task WriteSetDrCtrgOff();

        Task WriteSetDrManOn();

        Task WriteSetDrManOff();

        Task WriteUpArrowOn();

        Task WriteUpArrowOff();

        Task WriteDownArrowOn();

        Task WriteDownArrowOff();
    }
}
