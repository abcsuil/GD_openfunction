using S7.Net;
using System.Windows;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        private bool resetOffFlag;

        // Properties
        public bool BtnLedElCusMode { get; private set; }


        // Functions
        partial void StaticBtnViewRefreshValues(byte[] VB2403_VB2404)
        {
            BtnLedElCusMode = Boolean.GetValue(VB2403_VB2404.Skip(1).Take(1).ToArray()[0], 0);
        }

        public async Task WriteResetOn()
        {
            if (!resetOffFlag)
            {
                await Task.Run(() =>
                {
                    s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, true, 2);
                });
            }
        }

        public async Task WriteResetOff()
        {
            setDrAutoOffFlag = true;

            await Task.Run(() =>
            {
                Thread.Sleep(100);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, false, 2);
                Thread.Sleep(100);
            });

            setDrAutoOffFlag = false;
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
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, value, 1);
            });
        }

        public Task WriteElCusMode(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2405, value, 0);
            });
        }
    }
}
