using S7.Net.Types;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public bool DI00 { get; private set; }

        public bool DI01 { get; private set; }

        public bool DI02 { get; private set; }

        public bool DI03 { get; private set; }

        public bool DI04 { get; private set; }

        public bool DI05 { get; private set; }

        public bool DI06 { get; private set; }

        public bool DI07 { get; private set; }

        public bool DI10 { get; private set; }

        public bool DI11 { get; private set; }

        public bool DI12 { get; private set; }

        public bool DI13 { get; private set; }

        public bool DI14 { get; private set; }

        public bool DI15 { get; private set; }

        public bool DI16 { get; private set; }

        public bool DI17 { get; private set; }

        public bool DI20 { get; private set; }

        public bool DI21 { get; private set; }

        public bool DQb6 { get; private set; }

        public bool DQb7 { get; private set; }

        public bool DQ00 { get; private set; }

        public bool DQ01 { get; private set; }

        public bool DQ02 { get; private set; }

        public bool DQ03 { get; private set; }

        public bool DQ04 { get; private set; }

        public bool DQ05 { get; private set; }

        public bool DQ06 { get; private set; }

        public bool DQ07 { get; private set; }

        public bool DQ10 { get; private set; }

        public bool DQ11 { get; private set; }

        public bool DQ12 { get; private set; }

        public bool DQ13 { get; private set; }

        public bool OneClickCalibLed { get; private set; }

        public float AIW16 { get; private set; }

        public float AIW18 { get; private set; }


        // Functions
        partial void ServiceFuncViewRefreshValues(byte[] IB0_IB2, byte[] QB0_QB1, byte[] VB2403_VB2404, byte[] VDF2500_VDF2514)
        {
            DI00 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 0);
            DI01 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 1);
            DI02 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 2);
            DI03 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 3);
            DI04 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 4);
            DI05 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 5);
            DI06 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 6);
            DI07 = Boolean.GetValue(IB0_IB2.Skip(0).Take(1).ToArray()[0], 7);
            DI10 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 0);
            DI11 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 1);
            DI12 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 2);
            DI13 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 3);
            DI14 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 4);
            DI15 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 5);
            DI16 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 6);
            DI17 = Boolean.GetValue(IB0_IB2.Skip(1).Take(1).ToArray()[0], 7);
            DI20 = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 0);
            DI21 = Boolean.GetValue(IB0_IB2.Skip(2).Take(1).ToArray()[0], 1);

            DQ00 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 0);
            DQ01 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 1);
            DQ02 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 2);
            DQ03 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 3);
            DQ04 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 4);
            DQ05 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 5);
            DQ06 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 6);
            DQ07 = Boolean.GetValue(QB0_QB1.Skip(0).Take(1).ToArray()[0], 7);
            DQ10 = Boolean.GetValue(QB0_QB1.Skip(1).Take(1).ToArray()[0], 0);
            DQ11 = Boolean.GetValue(QB0_QB1.Skip(1).Take(1).ToArray()[0], 1);
            DQ12 = Boolean.GetValue(QB0_QB1.Skip(1).Take(1).ToArray()[0], 2);
            DQ13 = Boolean.GetValue(QB0_QB1.Skip(1).Take(1).ToArray()[0], 3);

            OneClickCalibLed = Boolean.GetValue(VB2403_VB2404.Skip(0).Take(1).ToArray()[0], 2);

            AIW16 = Real.FromByteArray(VDF2500_VDF2514.Skip(0).Take(4).ToArray());
            AIW18 = Real.FromByteArray(VDF2500_VDF2514.Skip(4).Take(4).ToArray());
        }
    }
}
