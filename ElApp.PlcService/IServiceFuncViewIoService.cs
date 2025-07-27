using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool DI00 { get; }

        public bool DI01 { get; }

        public bool DI02 { get; }

        public bool DI03 { get; }

        public bool DI04 { get; }

        public bool DI05 { get; }

        public bool DI06 { get; }

        public bool DI07 { get; }

        public bool DI10 { get; }

        public bool DI11 { get; }

        public bool DI12 { get; }

        public bool DI13 { get; }

        public bool DI14 { get; }

        public bool DI15 { get; }

        public bool DI16 { get; }

        public bool DI17 { get; }

        public bool DI20 { get; }

        public bool DI21 { get; }

        public bool DQb6 { get; }

        public bool DQb7 { get; }

        public bool DQ00 { get; }

        public bool DQ01 { get; }

        public bool DQ02 { get; }

        public bool DQ03 { get; }

        public bool DQ04 { get; }

        public bool DQ05 { get; }

        public bool DQ06 { get; }

        public bool DQ07 { get; }

        public bool DQ10 { get; }

        public bool DQ11 { get; }

        public bool DQ12 { get; }

        public bool DQ13 { get; }

        public bool OneClickCalibLed { get; }

        public float AIW16 { get; }

        public float AIW18 { get; }
    }
}
