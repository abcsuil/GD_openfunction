using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool MechLimitBlock { get; }

        public bool SoftLimitBlock { get; }

        public bool BreakDetectEnable { get; }

        public float SoftLimitExt31 { get; }

        public float SoftLimitInt31 { get; }

        public float SoftLimitExt32 { get; }

        public float SoftLimitInt32 { get; }

        public ushort FlutingActDelay { get; }

        public ushort LinerActDelay { get; }

        public float FlutLinerBreakWidth { get; }

        public float ObjectWidthFilterValue { get; }

        public ushort SamplingFreq { get; }

        public ushort SamplingTime { get; }
    }
}
