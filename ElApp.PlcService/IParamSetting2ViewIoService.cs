using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public ushort FlutingSensorSendToPlc { get; }

        public ushort LinearSensorSendToPlc { get; }

        public ushort FlutingSensorRecvFromPlc { get; }

        public ushort LinearSensorRecvFromPlc { get; }

        public float FlutingOpSensorPos { get; }

        public float FlutingDrSensorPos { get; }

        public float LinearOpSensorPos { get; }

        public float LinearDrSensorPos { get; }

        Task WriteCommResetOn();

        Task WriteCommResetOff();
    }
}
