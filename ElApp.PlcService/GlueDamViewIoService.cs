using S7.Net;
using S7.Net.Types;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public bool Group0CommStatus { get; private set; }

        public bool Group1CommStatus { get; private set; }

        public float FlutingOpSideSensor { get; private set; }

        public float FlutingDrSideSensor { get; private set; }

        public float LinerOpSideSensor { get; private set; }

        public float LinerDrSideSensor { get; private set; }

        public float ContactPlateOpPos { get; private set; }

        public float ContactPlateDrPos { get; private set; }

        public float FlutingWidth { get; private set; }

        public float LinerWidth { get; private set; }

        public float OpSideOffset { get; private set; }

        public float DrSideOffset { get; private set; }

        public float GlueGrooveWidth { get; private set; }

        public float CpOpSideSensor { get; private set; }

        public float CpDrSideSensor { get; private set; }


        // Functions
        partial void GlueDamViewRefreshValues(byte[] VB0_VB719)
        {
            Group0CommStatus = Boolean.GetValue(VB0_VB719.Skip(16).Take(1).ToArray()[0], 7);
            Group1CommStatus = Boolean.GetValue(VB0_VB719.Skip(17).Take(1).ToArray()[0], 0);
            FlutingOpSideSensor = Real.FromByteArray(VB0_VB719.Skip(302).Take(4).ToArray());
            FlutingDrSideSensor = Real.FromByteArray(VB0_VB719.Skip(306).Take(4).ToArray());
            LinerOpSideSensor = Real.FromByteArray(VB0_VB719.Skip(310).Take(4).ToArray());
            LinerDrSideSensor = Real.FromByteArray(VB0_VB719.Skip(314).Take(4).ToArray());
            ContactPlateOpPos = Real.FromByteArray(VB0_VB719.Skip(318).Take(4).ToArray());
            ContactPlateDrPos = Real.FromByteArray(VB0_VB719.Skip(322).Take(4).ToArray());
            FlutingWidth = Real.FromByteArray(VB0_VB719.Skip(388).Take(4).ToArray());
            LinerWidth = Real.FromByteArray(VB0_VB719.Skip(424).Take(4).ToArray());
            OpSideOffset = Real.FromByteArray(VB0_VB719.Skip(12).Take(4).ToArray());
            DrSideOffset = Real.FromByteArray(VB0_VB719.Skip(8).Take(4).ToArray());
            GlueGrooveWidth = Real.FromByteArray(VB0_VB719.Skip(438).Take(4).ToArray());
            CpOpSideSensor = Real.FromByteArray(VB0_VB719.Skip(250).Take(4).ToArray());
            CpDrSideSensor = Real.FromByteArray(VB0_VB719.Skip(254).Take(4).ToArray());
        }

        public Task WriteDrSidePlatePlus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 429, value, 0);
            });
        }

        public Task WriteDrSidePlateMinus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 429, value, 1);
            });
        }

        public Task WriteOpSidePlatePlus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 429, value, 2);
            });
        }

        public Task WriteOpSidePlateMinus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 429, value, 3);
            });
        }

        public Task WriteDrSideOffset(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 8, value, -1);
            });
        }

        public Task WriteOpSideOffset(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 12, value, -1);
            });
        }

        public Task WriteOneClickCalib(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2201, value, 0);
            });
        }
    }
}
