using S7.Net;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public bool BtnLedElCusMode { get; private set; }


        // Functions
        partial void StaticBtnViewRefreshValues(byte[] VB2400_2407)
        {
            BtnLedElCusMode = Boolean.GetValue(VB2400_2407.Skip(4).Take(1).ToArray()[0], 0);
        }

        public async Task WriteReset()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2201, true, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2201, false, 0);
            });
        }

        public Task WriteTilingPaper(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 16, value, 0);
            });
        }

        public Task WriteBackingPaper(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 16, value, 1);
            });
        }

        public Task WriteManAutoOpMode(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.Input, 0, 1, value, 5);
            });
        }

        public Task WriteElCusMode(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, value, 1);
            });
        }
    }
}
