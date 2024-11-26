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
        partial void HeaderViewRefreshValues(byte[] VDF000_VDF046, byte[] VW662, byte[] VB2403_VB2404)
        {
            ManAutoLed = Boolean.GetValue(VB2403_VB2404.Skip(1).Take(1).ToArray()[0], 1);
            PlateFollowFluting = Boolean.GetValue(VDF000_VDF046.Skip(16).Take(1).ToArray()[0], 2);
            PlateFollowLiner = Boolean.GetValue(VDF000_VDF046.Skip(16).Take(1).ToArray()[0], 3);
            CustomPopup = Word.FromByteArray(VW662.Skip(0).Take(2).ToArray());
        }
    }
}
