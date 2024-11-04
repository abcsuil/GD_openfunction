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

        public Task WriteSetFlutingDr()
        {
            return Task.Run(() =>
            {

            });
        }

        public Task WriteSetLinerDr()
        {
            return Task.Run(() =>
            {

            });
        }
    }
}
