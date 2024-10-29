using ElApp.Core;
using ElApp.PlcService;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ParamSettingViewModel : BindableBase, INavigationAware
    {
        // Fields
        private bool mechLimitBlock;
        private bool softLimitBlock;
        private bool breakDetectEnable;
        private float softLimitExt31;
        private float softLimitInt31;
        private float softLimitExt32;
        private float softLimitInt32;
        private ushort flutingActDelay;
        private ushort linerActDelay;
        private float flutLinerBreakWidth;
        private float objectWidthFilterValue;
        private ushort samplingFreq;
        private ushort samplingTime;

        private readonly IPlcService plcService;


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

        public ushort FlutingActDelay
        {
            get { return flutingActDelay; }
            set { SetProperty(ref flutingActDelay, value); }
        }

        public ushort LinerActDelay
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

        public ushort SamplingFreq
        {
            get { return samplingFreq; }
            set { SetProperty(ref samplingFreq, value); }
        }

        public ushort SamplingTime
        {
            get { return samplingTime; }
            set { SetProperty(ref samplingTime, value); }
        }


        // Ctor
        public ParamSettingViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.PropertyChanged += OnPropertyChanged;

        }

        private async void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (nameof(MechLimitBlock) == e.PropertyName)
            {
                await this.plcService.WriteMechLimitBlock(MechLimitBlock);
            }
            else if (nameof(SoftLimitBlock) == e.PropertyName)
            {
                await this.plcService.WriteSoftLimitBlock(SoftLimitBlock);
            }
            else if (nameof(BreakDetectEnable) == e.PropertyName)
            {
                await this.plcService.WriteBreakDetectEnable(BreakDetectEnable);
            }
            else if (nameof(SamplingTime) == e.PropertyName)
            {
                await this.plcService.WriteSamplingTime(SamplingTime);
            }
        }


        // Functions
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            MechLimitBlock = this.plcService.MechLimitBlock;
            SoftLimitBlock = this.plcService.SoftLimitBlock;
            BreakDetectEnable = this.plcService.BreakDetectEnable;
            SoftLimitExt31 = this.plcService.SoftLimitExt31;
            SoftLimitInt31 = this.plcService.SoftLimitInt31;
            SoftLimitExt32 = this.plcService.SoftLimitExt32;
            SoftLimitInt32 = this.plcService.SoftLimitInt32;
            FlutingActDelay = this.plcService.FlutingActDelay;
            LinerActDelay = this.plcService.LinerActDelay;
            FlutLinerBreakWidth = this.plcService.FlutLinerBreakWidth;
            ObjectWidthFilterValue = this.plcService.ObjectWidthFilterValue;
            SamplingFreq = this.plcService.SamplingFreq;
            SamplingTime = this.plcService.SamplingTime;
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
    }
}
