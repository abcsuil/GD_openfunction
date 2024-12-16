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
        partial void ParamSetting2ViewRefreshValues(byte[] VW100_VW102, byte[] VW120_VW122, byte[] VDF302_VDF322)
        {
            FlutingSensorSendToPlc = Word.FromByteArray(VW100_VW102.Skip(0).Take(2).ToArray());
            LinearSensorSendToPlc = Word.FromByteArray(VW100_VW102.Skip(2).Take(2).ToArray());
            FlutingSensorRecvFromPlc = Word.FromByteArray(VW120_VW122.Skip(0).Take(2).ToArray());
            LinearSensorRecvFromPlc = Word.FromByteArray(VW120_VW122.Skip(2).Take(2).ToArray());
            FlutingOpSensorPos = Real.FromByteArray(VDF302_VDF322.Skip(0).Take(4).ToArray());
            FlutingDrSensorPos = Real.FromByteArray(VDF302_VDF322.Skip(4).Take(4).ToArray());
            LinearOpSensorPos = Real.FromByteArray(VDF302_VDF322.Skip(8).Take(4).ToArray());
            LinearDrSensorPos = Real.FromByteArray(VDF302_VDF322.Skip(12).Take(4).ToArray());
        }


        // Functions
        public Task WriteCommResetOn()
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.Memory, 0, 28, true, 1);
            });
        }

        public Task WriteCommResetOff()
        {
            return Task.Run(async () =>
            {
                await Task.Delay(100);
                s7Protocol.WriteToPLC(DataType.Memory, 0, 28, false, 1);
            });
        }
    }
}
