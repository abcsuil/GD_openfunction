using S7.Net;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public bool BtnLedLinerDrAuto { get; private set; }

        public bool BtnLedLinerDrCtrg { get; private set; }

        public bool BtnLedLinerDrMan { get; private set; }


        // Functions
        partial void ElTracViewRefreshValues(byte[] VB0_VB719)
        {
            BtnLedLinerDrAuto = Boolean.GetValue(VB0_VB719.Skip(155).Take(1).ToArray()[0], 0);
            BtnLedLinerDrCtrg = Boolean.GetValue(VB0_VB719.Skip(155).Take(1).ToArray()[0], 1);
            BtnLedLinerDrMan = Boolean.GetValue(VB0_VB719.Skip(155).Take(1).ToArray()[0], 2);
        }

        public async Task WriteSetFlutingDrAutoOn()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 2);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 2);
            });
        }

        public async Task WriteSetFlutingDrAutoOff()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
            });
        }

        public async Task WriteSetFlutingDrCtrgOn()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 2);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 2);
            });
        }

        public async Task WriteSetFlutingDrCtrgOff()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
            });
        }

        public async Task WriteSetLinerDrManOn()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 0);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, false, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, false, 1);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 2);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 2);
            });
        }

        public async Task WriteSetLinerDrManOff()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 105, true, 3);
                Thread.Sleep(30);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
            });
        }
    }
}
