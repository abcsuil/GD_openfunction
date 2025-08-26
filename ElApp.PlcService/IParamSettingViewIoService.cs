using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.RightsManagement;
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

        public float FlutingActDelay { get; }

        public float LinerActDelay { get; }

        public float FlutLinerBreakWidth { get; }

        public float ObjectWidthFilterValue { get; }

        public ushort SamplingFreq { get; }

        public float SamplingTime { get; }

        public bool FlutingRvsDirection { get; }

        public bool LinerRvsDirection { get; }

        public bool HydraulicMotorSwitch { get; }

        public float GlueDamHsMoveRange { get; }
        public bool EncoderSwitch { get; }

        Task WriteMechLimitBlock(bool value);

        Task WriteSoftLimitBlock(bool value);

        Task WriteBreakDetectEnable(bool value);

        Task WriteSoftLimitExt31(float value);

        Task WriteSoftLimitInt31(float value);

        Task WriteSoftLimitExt32(float value);

        Task WriteSoftLimitInt32(float value);

        Task WriteFlutingActDelay(float value);

        Task WriteLinerActDelay(float value);

        Task WriteFlutLinerBreakWidth(float value);

        Task WriteObjectWidthFilterValue(float value);

        Task WriteSamplingFreq(ushort value);

        Task WriteSamplingTime(float value);

        Task WriteFlutingRvsDirection(bool value);

        Task WriteLinerRvsDirection(bool value);

        Task WriteHydraulicMotorSwitch(bool value);

        Task WriteGlueDamHsMoveRange(float value);
        Task WriteEncoderSwitch(bool value);
    }
}
