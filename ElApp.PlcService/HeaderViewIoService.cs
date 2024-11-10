using S7.Net.Types;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        public bool ManAutoLed { get; private set; }

        public bool PlateFollowFluting { get; private set; }

        public bool PlateFollowLiner { get; private set; }

        public ushort CustomPopup { get; private set; }


        // Functions
        partial void HeaderViewRefreshValues(byte[] VB0_VB719, byte[] QB0_QB1)
        {
            ManAutoLed = Boolean.GetValue(QB0_QB1.Skip(1).Take(1).ToArray()[0], 1);
            PlateFollowFluting = Boolean.GetValue(VB0_VB719.Skip(16).Take(1).ToArray()[0], 2);
            PlateFollowLiner = Boolean.GetValue(VB0_VB719.Skip(16).Take(1).ToArray()[0], 3);
            CustomPopup = Word.FromByteArray(VB0_VB719.Skip(662).Take(2).ToArray());
        }
    }
}
