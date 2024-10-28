using ElApp.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ParamSettingViewModel : NavigationViewModel
    {
        // Fields
        private bool mechLimitBlock;
        private bool softLimitBlock;
        private bool breakDetectEnable;
        private float softLimitExt31;
        private float softLimitInt31;
        private float softLimitExt32;
        private float softLimitInt32;
        private float flutingActDelay;
        private float linerActDelay;
        private float flutLinerBreakWidth;
        private float objectWidthFilterValue;
        private float samplingFreq;
        private float samplingTime;


        // Properties
        public bool MechLimitBlock
        {
            get { return mechLimitBlock; }
            set { SetProperty(ref mechLimitBlock, value); }
        }

        public bool SoftLimitBlock
        {
            get { return softLimitBlock; }
            set { SetProperty(ref softLimitBlock, value); }
        }

        public bool BreakDetectEnable
        {
            get { return breakDetectEnable; }
            set { SetProperty(ref breakDetectEnable, value); }
        }

        public float SoftLimitExt31
        {
            get { return softLimitExt31; }
            set { SetProperty(ref softLimitExt31, value); }
        }

        public float SoftLimitInt31
        {
            get { return softLimitInt31; }
            set { SetProperty(ref softLimitInt31, value); }
        }

        public float SoftLimitExt32
        {
            get { return softLimitExt32; }
            set { SetProperty(ref softLimitExt32, value); }
        }

        public float SoftLimitInt32
        {
            get { return softLimitInt32; }
            set { SetProperty(ref softLimitInt32, value); }
        }

        public float FlutingActDelay
        {
            get { return flutingActDelay; }
            set { SetProperty(ref flutingActDelay, value); }
        }

        public float LinerActDelay
        {
            get { return linerActDelay; }
            set { SetProperty(ref linerActDelay, value); }
        }

        public float FlutLinerBreakWidth
        {
            get { return flutLinerBreakWidth; }
            set { SetProperty(ref flutLinerBreakWidth, value); }
        }

        public float ObjectWidthFilterValue
        {
            get { return objectWidthFilterValue; }
            set { SetProperty(ref objectWidthFilterValue, value); }
        }

        public float SamplingFreq
        {
            get { return samplingFreq; }
            set { SetProperty(ref samplingFreq, value); }
        }

        public float SamplingTime
        {
            get { return samplingTime; }
            set { SetProperty(ref samplingTime, value); }
        }
    }
}
