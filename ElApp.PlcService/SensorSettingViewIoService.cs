using S7.Net;
using S7.Net.Types;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public float Range32 { get; private set; }

        public float Range31 { get; private set; }

        public float SystemOffset31 { get; private set; }

        public float SystemOffset32 { get; private set; }

        public float FixedLength31 { get; private set; }

        public float FixedLength32 { get; private set; }

        public float SlowInterval31 { get; private set; }

        public float NeuInter31 { get; private set; }

        public float SlowInterval32 { get; private set; }

        public float NeuInter32 { get; private set; }


        // Functions
        partial void SensorSettingViewRefreshValues(byte[] VDF000_VDF046, byte[] VDF500_VDF524)
        {
            Range32 = Real.FromByteArray(VDF000_VDF046.Skip(4).Take(4).ToArray());
            Range31 = Real.FromByteArray(VDF000_VDF046.Skip(0).Take(4).ToArray());
            SystemOffset31 = Real.FromByteArray(VDF500_VDF524.Skip(16).Take(4).ToArray());
            SystemOffset32 = Real.FromByteArray(VDF500_VDF524.Skip(20).Take(4).ToArray());
            FixedLength31 = Real.FromByteArray(VDF000_VDF046.Skip(18).Take(4).ToArray());
            FixedLength32 = Real.FromByteArray(VDF000_VDF046.Skip(22).Take(4).ToArray());
            SlowInterval31 = Real.FromByteArray(VDF000_VDF046.Skip(34).Take(4).ToArray());
            NeuInter31 = Real.FromByteArray(VDF000_VDF046.Skip(38).Take(4).ToArray());
            SlowInterval32 = Real.FromByteArray(VDF000_VDF046.Skip(42).Take(4).ToArray());
            NeuInter32 = Real.FromByteArray(VDF000_VDF046.Skip(46).Take(4).ToArray());
        }

        public Task WriteRange32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 4, value, -1);
            });
        }

        public Task WriteRange31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 0, value, -1);
            });
        }

        public Task WriteSystemOffset32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 520, value, -1);
            });
        }

        public Task WriteSystemOffset31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 516, value, -1);
            });
        }

        public Task WriteFixedLength32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 22, value, -1);
            });
        }

        public Task WriteFixedLength31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 18, value, -1);
            });
        }

        public Task WriteSlowInterval32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 42, value, -1);
            });
        }

        public Task WriteSlowInterval31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 34, value, -1);
            });
        }

        public Task WriteNeuInter32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 46, value, -1);
            });
        }

        public Task WriteNeuInter31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 38, value, -1);
            });
        }
    }
}
