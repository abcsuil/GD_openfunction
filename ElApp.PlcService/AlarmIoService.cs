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

        partial void AlarmDataRefreshValues(byte[] ba1, byte[] ba2, byte[] ba3, byte[] ba4)
        {
            OpSideSensorError = Boolean.GetValue(ba1.Skip(17).Take(1).ToArray()[0], 2);
            DrSideSensorError = Boolean.GetValue(ba1.Skip(17).Take(1).ToArray()[0], 1);
            OpSideExMechLimit = Boolean.GetValue(ba4.Skip(2).Take(1).ToArray()[0], 3);
            DrSideExMechLimit = Boolean.GetValue(ba4.Skip(2).Take(1).ToArray()[0], 1);
            OpSideInMechLimit = Boolean.GetValue(ba4.Skip(2).Take(1).ToArray()[0], 2);
            DrSideInMechLimit = Boolean.GetValue(ba4.Skip(2).Take(1).ToArray()[0], 0);
            OpSideMaxLimit = Boolean.GetValue(ba2.Skip(0).Take(1).ToArray()[0], 0);
            OpSideMinLimit = Boolean.GetValue(ba2.Skip(0).Take(1).ToArray()[0], 1);
            DrSideMaxLimit = Boolean.GetValue(ba2.Skip(0).Take(1).ToArray()[0], 2);
            DrSideMinLimit = Boolean.GetValue(ba2.Skip(0).Take(1).ToArray()[0], 3);
            FlutingBreak = Boolean.GetValue(ba3.Skip(0).Take(1).ToArray()[0], 0);
            LinerBreak = Boolean.GetValue(ba3.Skip(0).Take(1).ToArray()[0], 1);
        }
    }
}
