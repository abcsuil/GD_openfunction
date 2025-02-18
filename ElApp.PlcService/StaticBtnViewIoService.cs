using S7.Net;
using System.Windows;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        //private bool resetOffFlag;

        // Properties
        public bool BtnLedElCusMode { get; private set; }

        public bool FfBtnIsChecked { get; private set; }

        public bool FlBtnIsChecked { get; private set; }


        // Functions
        partial void StaticBtnViewRefreshValues(byte[] VDF000_VDF046, byte[] VB2403_VB2404)
        {
            FfBtnIsChecked = Boolean.GetValue(VDF000_VDF046.Skip(16).Take(1).ToArray()[0], 0);
            FlBtnIsChecked = Boolean.GetValue(VDF000_VDF046.Skip(16).Take(1).ToArray()[0], 1);
            BtnLedElCusMode = Boolean.GetValue(VB2403_VB2404.Skip(1).Take(1).ToArray()[0], 0);
        }

        public async Task WriteResetOn()
        {
            await Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, true, 2);
            });
        }

        public async Task WriteResetOff()
        {
            await Task.Run(async () =>
            {
                await Task.Delay(100);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, false, 2);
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
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2251, value, 1);
            });
        }

        public Task WriteElCusMode(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2251, value, 0);
            });
        }
    }
}
