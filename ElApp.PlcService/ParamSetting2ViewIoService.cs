using S7.Net;
using S7.Net.Types;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public ushort FlutingSensorSendToPlc { get; private set; }

        public ushort LinearSensorSendToPlc { get; private set; }

        public ushort FlutingSensorRecvFromPlc { get; private set; }

        public ushort LinearSensorRecvFromPlc { get; private set; }

        public float FlutingOpSensorPos { get; private set; }

        public float FlutingDrSensorPos { get; private set; }

        public float LinearOpSensorPos { get; private set; }

        public float LinearDrSensorPos { get; private set; }


        // Ctor
        partial void ParamSetting2ViewRefreshValues(byte[] VB0_VB719)
        {
            FlutingSensorSendToPlc = Word.FromByteArray(VB0_VB719.Skip(100).Take(2).ToArray());
            LinearSensorSendToPlc = Word.FromByteArray(VB0_VB719.Skip(200).Take(2).ToArray());
            FlutingSensorRecvFromPlc = Word.FromByteArray(VB0_VB719.Skip(50).Take(2).ToArray());
            LinearSensorRecvFromPlc = Word.FromByteArray(VB0_VB719.Skip(150).Take(2).ToArray());
            FlutingOpSensorPos = Real.FromByteArray(VB0_VB719.Skip(302).Take(4).ToArray());
            FlutingDrSensorPos = Real.FromByteArray(VB0_VB719.Skip(306).Take(4).ToArray());
            LinearOpSensorPos = Real.FromByteArray(VB0_VB719.Skip(310).Take(4).ToArray());
            LinearDrSensorPos = Real.FromByteArray(VB0_VB719.Skip(314).Take(4).ToArray());
        }


        // Functions
        public Task WriteCommReset(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.Memory, 0, 28, value, 1);
            });
        }
    }
}
