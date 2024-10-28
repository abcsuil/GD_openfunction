using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        public bool MechLimitBlock { get; private set; }

        public bool SoftLimitBlock { get; private set; }

        public bool BreakDetectEnable { get; private set; }

        public float SoftLimitExt31 { get; private set; }

        public float SoftLimitInt31 { get; private set; }

        public float SoftLimitExt32 { get; private set; }

        public float SoftLimitInt32 { get; private set; }

        public ushort FlutingActDelay { get; private set; }

        public ushort LinerActDelay { get; private set; }

        public float FlutLinerBreakWidth { get; private set; }

        public float ObjectWidthFilterValue { get; private set; }

        public ushort SamplingFreq { get; private set; }

        public ushort SamplingTime { get; private set; }


        // Functions
        partial void ParamSettingViewRefreshValues(byte[] VB0_VB719, byte[] VB2200_2219, byte[] VB2250_2251, byte[] VB2304_2307)
        {
            MechLimitBlock = Boolean.GetValue(VB0_VB719.Skip(16).Take(1).ToArray()[0], 4);
            SoftLimitBlock = Boolean.GetValue(VB0_VB719.Skip(17).Take(1).ToArray()[0], 5);
            BreakDetectEnable = Boolean.GetValue(VB2250_2251.Skip(0).Take(1).ToArray()[0], 0);
            SoftLimitExt31 = Real.FromByteArray(VB0_VB719.Skip(500).Take(4).ToArray());
            SoftLimitInt31 = Real.FromByteArray(VB0_VB719.Skip(504).Take(4).ToArray());
            SoftLimitExt32 = Real.FromByteArray(VB0_VB719.Skip(508).Take(4).ToArray());
            SoftLimitInt32 = Real.FromByteArray(VB0_VB719.Skip(512).Take(4).ToArray());
            FlutingActDelay = Word.FromByteArray(VB2200_2219.Skip(12).Take(2).ToArray());
            LinerActDelay = Word.FromByteArray(VB2200_2219.Skip(14).Take(2).ToArray());
            FlutLinerBreakWidth = Real.FromByteArray(VB2304_2307.Skip(0).Take(4).ToArray());
            ObjectWidthFilterValue = Real.FromByteArray(VB0_VB719.Skip(524).Take(4).ToArray());
            SamplingFreq = Word.FromByteArray(VB0_VB719.Skip(650).Take(2).ToArray());
            SamplingTime = Word.FromByteArray(VB0_VB719.Skip(652).Take(2).ToArray());
        }
    }
}
