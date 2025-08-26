using S7.Net;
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
        // Properties
        public bool EncoderSwitch { get; private set; }
        public bool MechLimitBlock { get; private set; }

        public bool SoftLimitBlock { get; private set; }

        public bool BreakDetectEnable { get; private set; }

        public float SoftLimitExt31 { get; private set; }

        public float SoftLimitInt31 { get; private set; }

        public float SoftLimitExt32 { get; private set; }

        public float SoftLimitInt32 { get; private set; }

        public float FlutingActDelay { get; private set; }

        public float LinerActDelay { get; private set; }

        public float FlutLinerBreakWidth { get; private set; }

        public float ObjectWidthFilterValue { get; private set; }

        public ushort SamplingFreq { get; private set; }

        public float SamplingTime { get; private set; }

        public bool FlutingRvsDirection { get; private set; }

        public bool LinerRvsDirection { get; private set; }

        public bool HydraulicMotorSwitch { get; private set; }

        public float GlueDamHsMoveRange { get; private set; }


        // Functions
        partial void ParamSettingViewRefreshValues(byte[] VDF000_VDF046, byte[] VDF500_VDF524, byte[] VW650_VW652, byte[] VB2200_VW2224, byte[] VB2250, byte[] VDF2300_VDF2304, byte[] VDF3900)
        {
            MechLimitBlock = Boolean.GetValue(VDF000_VDF046.Skip(16).Take(1).ToArray()[0], 4);
            SoftLimitBlock = Boolean.GetValue(VDF000_VDF046.Skip(17).Take(1).ToArray()[0], 5);
            BreakDetectEnable = Boolean.GetValue(VB2250.Skip(0).Take(1).ToArray()[0], 0);
            SoftLimitExt31 = Real.FromByteArray(VDF500_VDF524.Skip(0).Take(4).ToArray());
            SoftLimitInt31 = Real.FromByteArray(VDF500_VDF524.Skip(4).Take(4).ToArray());
            SoftLimitExt32 = Real.FromByteArray(VDF500_VDF524.Skip(8).Take(4).ToArray());
            SoftLimitInt32 = Real.FromByteArray(VDF500_VDF524.Skip(12).Take(4).ToArray());
            FlutingActDelay = Real.FromByteArray(VB2200_VW2224.Skip(12).Take(4).ToArray());
            LinerActDelay = Real.FromByteArray(VB2200_VW2224.Skip(16).Take(4).ToArray());
            FlutLinerBreakWidth = Real.FromByteArray(VDF2300_VDF2304.Skip(4).Take(4).ToArray());
            ObjectWidthFilterValue = Real.FromByteArray(VDF500_VDF524.Skip(24).Take(4).ToArray());
            SamplingFreq = Word.FromByteArray(VW650_VW652.Skip(0).Take(2).ToArray());
            SamplingTime = Real.FromByteArray(VB2200_VW2224.Skip(24).Take(4).ToArray());
            FlutingRvsDirection = Boolean.GetValue(VB2250.Skip(0).Take(1).ToArray()[0], 1);
            LinerRvsDirection = Boolean.GetValue(VB2250.Skip(0).Take(1).ToArray()[0], 2);
            HydraulicMotorSwitch = Boolean.GetValue(VB2250.Skip(0).Take(1).ToArray()[0], 3);
            GlueDamHsMoveRange = Real.FromByteArray(VDF2300_VDF2304.Skip(0).Take(4).ToArray());
            EncoderSwitch = Boolean.GetValue(VDF3900.Skip(0).Take(1).ToArray()[0], 1);
        }


        // Functions 
        public Task WriteMechLimitBlock(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 16, value, 4);
            });
        }

        public Task WriteSoftLimitBlock(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 17, value, 5);
            });
        }

        public Task WriteBreakDetectEnable(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2250, value, 0);
            });
        }

        public Task WriteSoftLimitExt31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 500, value, -1);
            });
        }

        public Task WriteSoftLimitInt31(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 504, value, -1);
            });
        }

        public Task WriteSoftLimitExt32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 508, value, -1);
            });
        }

        public Task WriteSoftLimitInt32(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 512, value, -1);
            });
        }

        public Task WriteFlutingActDelay(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2212, value, -1);
            });
        }

        public Task WriteLinerActDelay(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2216, value, -1);
            });
        }

        public Task WriteFlutLinerBreakWidth(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2304, value, -1);
            });
        }

        public Task WriteObjectWidthFilterValue(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 524, value, -1);
            });
        }

        public Task WriteSamplingFreq(ushort value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 650, value, -1);
            });
        }

        public Task WriteSamplingTime(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2224, value, -1);
            });
        }

        public Task WriteFlutingRvsDirection(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2250, value, 1);
            });
        }

        public Task WriteLinerRvsDirection(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2250, value, 2);
            });
        }

        public Task WriteHydraulicMotorSwitch(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2250, value, 3);
            });
        }

        public Task WriteGlueDamHsMoveRange(float value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 2300, value, -1);
            });
        }
        
        public Task WriteEncoderSwitch(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 3900, value, 0);
            });
        }

    }
}
