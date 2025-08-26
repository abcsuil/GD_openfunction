using DryIoc.FastExpressionCompiler.LightExpression;
using ElApp.Core;
using ElApp.PlcService;
using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Converters;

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
        private float flutingActDelay;
        private float linerActDelay;
        private float flutLinerBreakWidth;
        private float objectWidthFilterValue;
        private ushort samplingFreq;
        private float samplingTime;
        private bool headerSpeedVis;
        private bool mainSensorVis;
        private bool flutingRvsDirection;
        private bool linerRvsDirection;
        private bool hydraulicMotorSwitch;
        private float glueDamHsMoveRange;

        private readonly IRegionManager regionManager;
        private readonly IPlcService plcService;
        private readonly IEventAggregator eventAggregator;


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

        public ushort SamplingFreq
        {
            get { return samplingFreq; }
            set { SetProperty(ref samplingFreq, value); }
        }

        public float SamplingTime
        {
            get { return samplingTime; }
            set { SetProperty(ref samplingTime, value); }
        }

        public bool HeaderSpeedVis
        {
            get { return headerSpeedVis; }
            set { SetProperty(ref headerSpeedVis, value); }
        }

        public bool MainSensorVis
        {
            get { return mainSensorVis; }
            set { SetProperty(ref mainSensorVis, value); }
        }

        public bool FlutingRvsDirection
        {
            get { return flutingRvsDirection; }
            set { SetProperty(ref flutingRvsDirection, value); }
        }

        public bool LinerRvsDirection
        {
            get { return linerRvsDirection; }
            set { SetProperty(ref linerRvsDirection, value); }
        }

        public bool HydraulicMotorSwitch
        {
            get { return hydraulicMotorSwitch; }
            set { SetProperty(ref hydraulicMotorSwitch, value); }
        }

        public float GlueDamHsMoveRange
        {
            get { return glueDamHsMoveRange; }
            set { SetProperty(ref glueDamHsMoveRange, value); }
        }

        private bool encoderSwitch;
        public bool EncoderSwitch
        {
            get { return encoderSwitch; }
            set { SetProperty(ref encoderSwitch, value); }
        }



        //private bool speedVis;
        public DelegateCommand<object> SoftLimitExt31EnterCommand { get; private set; }
        public DelegateCommand<object> SoftLimitInt31EnterCommand { get; private set; }
        public DelegateCommand<object> SoftLimitExt32EnterCommand { get; private set; }
        public DelegateCommand<object> SoftLimitInt32EnterCommand { get; private set; }
        public DelegateCommand<object> FlutingActDelayEnterCommand { get; private set; }
        public DelegateCommand<object> LinerActDelayEnterCommand { get; private set; }
        public DelegateCommand<object> FlutLinerBreakWidthEnterCommand { get; private set; }
        public DelegateCommand<object> ObjectWidthFilterValueEnterCommand { get; private set; }
        public DelegateCommand<object> SamplingFreqEnterCommand { get; private set; }
        public DelegateCommand<object> SamplingTimeEnterCommand { get; private set; }
        public DelegateCommand<object> GlueDamHsMoveRangeEnterCommand { get; private set; }
        public DelegateCommand OpenParamSetting2ViewCommand { get; private set; }


        // Ctor
        public ParamSettingViewModel(IRegionManager regionManager, IPlcService plcService, IEventAggregator eventAggregator)
        {
            this.regionManager = regionManager;
            this.plcService = plcService;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
            this.eventAggregator = eventAggregator;

            this.PropertyChanged += OnPropertyChanged;

            OpenParamSetting2ViewCommand = new DelegateCommand(OpenParamSetting2View);
            SoftLimitExt31EnterCommand = new DelegateCommand<object>(SoftLimitExt31Enter);
            SoftLimitInt31EnterCommand = new DelegateCommand<object>(SoftLimitInt31Enter);
            SoftLimitExt32EnterCommand = new DelegateCommand<object>(SoftLimitExt32Enter);
            SoftLimitInt32EnterCommand = new DelegateCommand<object>(SoftLimitInt32Enter);
            FlutingActDelayEnterCommand = new DelegateCommand<object>(FlutingActDelayEnter);
            LinerActDelayEnterCommand = new DelegateCommand<object>(LinerActDelayEnter);
            FlutLinerBreakWidthEnterCommand = new DelegateCommand<object>(FlutLinerBreakWidthEnter);
            ObjectWidthFilterValueEnterCommand = new DelegateCommand<object>(ObjectWidthFilterValueEnter);
            SamplingFreqEnterCommand = new DelegateCommand<object>(SamplingFreqEnter);
            SamplingTimeEnterCommand = new DelegateCommand<object>(SamplingTimeEnter);
            GlueDamHsMoveRangeEnterCommand = new DelegateCommand<object>(GlueDamHsMoveRangeEnter);
        }


        // Functions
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
            else if (nameof(FlutingRvsDirection) == e.PropertyName)
            {
                await this.plcService.WriteFlutingRvsDirection(FlutingRvsDirection);
            }
            else if (nameof(LinerRvsDirection) == e.PropertyName)
            {
                await this.plcService.WriteLinerRvsDirection(LinerRvsDirection);
            }
            else if (nameof(HydraulicMotorSwitch) == e.PropertyName)
            {
                await this.plcService.WriteHydraulicMotorSwitch(HydraulicMotorSwitch);
            }
            else if (nameof(EncoderSwitch) == e.PropertyName)
            {
                await this.plcService.WriteEncoderSwitch(EncoderSwitch);
            }

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            MechLimitBlock = this.plcService.MechLimitBlock;
            SoftLimitBlock = this.plcService.SoftLimitBlock;
            BreakDetectEnable = this.plcService.BreakDetectEnable;
            FlutingRvsDirection = this.plcService.FlutingRvsDirection;
            LinerRvsDirection = this.plcService.LinerRvsDirection;
            HydraulicMotorSwitch = this.plcService.HydraulicMotorSwitch;

            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string hdrspd = config.AppSettings.Settings["hdrspd"].Value;
            string mainsensor = config.AppSettings.Settings["mainsensor"].Value;

            if ("1" == hdrspd)
            {
                HeaderSpeedVis = true;
            }
            else
            {
                HeaderSpeedVis = false;
            }

            if ("1" == mainsensor)
            {
                MainSensorVis = true;
            }
            else
            {
                MainSensorVis = false;
            }

        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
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
            GlueDamHsMoveRange = this.plcService.GlueDamHsMoveRange;
        }

        private void SoftLimitExt31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSoftLimitExt31(float.Parse(tbx.Text));
            }
        }

        private void SoftLimitInt31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSoftLimitInt31(float.Parse(tbx.Text));
            }
        }

        private void SoftLimitExt32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSoftLimitExt32(float.Parse(tbx.Text));
            }
        }

        private void SoftLimitInt32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSoftLimitInt32(float.Parse(tbx.Text));
            }
        }

        private void FlutingActDelayEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteFlutingActDelay(float.Parse(tbx.Text));
            }
        }

        private void LinerActDelayEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteLinerActDelay(float.Parse(tbx.Text));
            }
        }

        private void FlutLinerBreakWidthEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteFlutLinerBreakWidth(float.Parse(tbx.Text));
            }
        }

        private void ObjectWidthFilterValueEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteObjectWidthFilterValue(float.Parse(tbx.Text));
            }
        }

        private void SamplingFreqEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSamplingFreq(ushort.Parse(tbx.Text));
            }
        }

        private void SamplingTimeEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSamplingTime(float.Parse(tbx.Text));
            }
        }

        private void GlueDamHsMoveRangeEnter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteGlueDamHsMoveRange(float.Parse(tbx.Text));
            }
        }

        private void OpenParamSetting2View()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ParamSetting2View");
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
