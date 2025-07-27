using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        public bool OpSideSensorError { get; private set; }

        public bool DrSideSensorError { get; private set; }

        public bool OpSideExMechLimit { get; private set; }

        public bool DrSideExMechLimit { get; private set; }

        public bool OpSideInMechLimit { get; private set; }

        public bool DrSideInMechLimit { get; private set; }

        public bool OpSideMaxLimit { get; private set; }

        public bool OpSideMinLimit { get; private set; }

        public bool DrSideMaxLimit { get; private set; }

        public bool DrSideMinLimit { get; private set; }

        public bool FlutingBreak { get; private set; }

        public bool LinerBreak { get; private set; }

        partial void AlarmDataRefreshValues(byte[] VDF000_VDF046, byte[] VB2200_VW2224, byte[] VB2403_VB2404, byte[] IB0_IB2)
        {
            OpSideSensorError = Boolean.GetValue(VDF000_VDF046.Skip(17).Take(1).ToArray()[0], 1);
            DrSideSensorError = Boolean.GetValue(VDF000_VDF046.Skip(17).Take(1).ToArray()[0], 2);

/*
            OpSideExMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 3);
            OpSideInMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 2);
            DrSideExMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 1);
            DrSideInMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 0);
*/


            OpSideExMechLimit = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 6);
            OpSideInMechLimit = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 7);
            DrSideExMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 0);
            DrSideInMechLimit = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 1);
            OpSideMaxLimit = Boolean.GetValue(VB2200_VW2224.Skip(0).Take(1).ToArray()[0], 0);
            OpSideMinLimit = Boolean.GetValue(VB2200_VW2224.Skip(0).Take(1).ToArray()[0], 1);
            DrSideMaxLimit = Boolean.GetValue(VB2200_VW2224.Skip(0).Take(1).ToArray()[0], 2);
            DrSideMinLimit = Boolean.GetValue(VB2200_VW2224.Skip(0).Take(1).ToArray()[0], 3);
            FlutingBreak = Boolean.GetValue(VB2403_VB2404.Skip(0).Take(1).ToArray()[0], 0);
            LinerBreak = Boolean.GetValue(VB2403_VB2404.Skip(0).Take(1).ToArray()[0], 1);
        }
    }
}
