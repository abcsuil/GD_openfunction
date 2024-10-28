using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public float Range32 { get; private set; }

        public float Range31 { get; private set; }

        public float SystemOffset31 { get; private set; }

        public float SystemOffset32 { get; private set; }

        public float SlowInterval31 { get; private set; }

        public float NeuInter31 { get; private set; }

        public float SlowInterval32 { get; private set; }

        public float NeuInter32 { get; private set; }


        // Functions
        partial void SensorSettingViewRefreshValues(byte[] VB0_VB719)
        {
            Range32 = Real.FromByteArray(VB0_VB719.Skip(4).Take(4).ToArray());
            Range31 = Real.FromByteArray(VB0_VB719.Skip(0).Take(4).ToArray());
            SystemOffset31 = Real.FromByteArray(VB0_VB719.Skip(516).Take(4).ToArray());
            SystemOffset32 = Real.FromByteArray(VB0_VB719.Skip(520).Take(4).ToArray());
            SlowInterval31 = Real.FromByteArray(VB0_VB719.Skip(34).Take(4).ToArray());
            NeuInter31 = Real.FromByteArray(VB0_VB719.Skip(38).Take(4).ToArray());
            SlowInterval32 = Real.FromByteArray(VB0_VB719.Skip(42).Take(4).ToArray());
            NeuInter32 = Real.FromByteArray(VB0_VB719.Skip(46).Take(4).ToArray());
        }
    }
}
