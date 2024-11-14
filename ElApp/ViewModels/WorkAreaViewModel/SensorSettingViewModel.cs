using ElApp.PlcService;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Windows.Controls;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class SensorSettingViewModel : BindableBase, INavigationAware
    {
        // Fields
        private float range32;
        private float range31;
        private float cpOpSideSensor;
        private float cpDrSideSensor;
        private float systemOffset31;
        private float systemOffset32;
        private float fixedLength31;
        private float fixedLength32;
        private float slowInterval31;
        private float neuInter31;
        private float slowInterval32;
        private float neuInter32;

        private readonly IPlcService plcService;


        // Properties
        public float Range32
        {
            get { return range32; }
            set { SetProperty(ref range32, value); }
        }

        public float Range31
        {
            get { return range31; }
            set { SetProperty(ref range31, value); }
        }

        public float CpOpSideSensor
        {
            get { return cpOpSideSensor; }
            set { SetProperty(ref cpOpSideSensor, value); }
        }

        public float CpDrSideSensor
        {
            get { return cpDrSideSensor; }
            set { SetProperty(ref cpDrSideSensor, value); }
        }

        public float SystemOffset32
        {
            get { return systemOffset32; }
            set { SetProperty(ref systemOffset32, value); }
        }


        public float SystemOffset31
        {
            get { return systemOffset31; }
            set { SetProperty(ref systemOffset31, value); }
        }

        public float FixedLength32
        {
            get { return fixedLength32; }
            set { SetProperty(ref fixedLength32, value); }
        }

        public float FixedLength31
        {
            get { return fixedLength31; }
            set { SetProperty(ref fixedLength31, value); }
        }

        public float SlowInterval32
        {
            get { return slowInterval32; }
            set { SetProperty(ref slowInterval32, value); }
        }

        public float SlowInterval31
        {
            get { return slowInterval31; }
            set { SetProperty(ref slowInterval31, value); }
        }

        public float NeuInter32
        {
            get { return neuInter32; }
            set { SetProperty(ref neuInter32, value); }
        }

        public float NeuInter31
        {
            get { return neuInter31; }
            set { SetProperty(ref neuInter31, value); }
        }

        public DelegateCommand<object> Range32EnterCommand { get; private set; }
        public DelegateCommand<object> Range31EnterCommand { get; private set; }
        public DelegateCommand<object> SystemOffset32EnterCommand { get; private set; }
        public DelegateCommand<object> SystemOffset31EnterCommand { get; private set; }
        public DelegateCommand<object> FixedLength32EnterCommand { get; private set; }
        public DelegateCommand<object> FixedLength31EnterCommand { get; private set; }
        public DelegateCommand<object> SlowInterval32EnterCommand { get; private set; }
        public DelegateCommand<object> SlowInterval31EnterCommand { get; private set; }
        public DelegateCommand<object> NeuInter32EnterCommand { get; private set; }
        public DelegateCommand<object> NeuInter31EnterCommand { get; private set; }


        // Ctor
        public SensorSettingViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            Range32EnterCommand = new DelegateCommand<object>(Range32Enter);
            Range31EnterCommand = new DelegateCommand<object>(Range31Enter);
            SystemOffset32EnterCommand = new DelegateCommand<object>(SystemOffset32Enter);
            SystemOffset31EnterCommand = new DelegateCommand<object>(SystemOffset31Enter);
            FixedLength32EnterCommand = new DelegateCommand<object>(FixedLength32Enter);
            FixedLength31EnterCommand = new DelegateCommand<object>(FixedLength31Enter);
            SlowInterval32EnterCommand = new DelegateCommand<object>(SlowInterval32Enter);
            SlowInterval31EnterCommand = new DelegateCommand<object>(SlowInterval31Enter);
            NeuInter32EnterCommand = new DelegateCommand<object>(NeuInter32Enter);
            NeuInter31EnterCommand = new DelegateCommand<object>(NeuInter31Enter);
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            Range32 = this.plcService.Range32;
            Range31 = this.plcService.Range31;
            CpOpSideSensor = this.plcService.CpOpSideSensor;
            CpDrSideSensor = this.plcService.CpDrSideSensor;
            SystemOffset31 = this.plcService.SystemOffset31;
            SystemOffset32 = this.plcService.SystemOffset32;
            FixedLength31 = this.plcService.FixedLength31;
            FixedLength32 = this.plcService.FixedLength32;
            SlowInterval31 = this.plcService.SlowInterval31;
            NeuInter31 = this.plcService.NeuInter31;
            SlowInterval32 = this.plcService.SlowInterval32;
            NeuInter32 = this.plcService.NeuInter32;
        }


        // Functions
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
        }

        private void Range32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteRange32(float.Parse(tbx.Text));
            }
        }

        private void Range31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteRange31(float.Parse(tbx.Text));
            }
        }

        private void SystemOffset32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSystemOffset32(float.Parse(tbx.Text));
            }
        }

        private void SystemOffset31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSystemOffset31(float.Parse(tbx.Text));
            }
        }

        private void FixedLength32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteFixedLength32(float.Parse(tbx.Text));
            }
        }

        private void FixedLength31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteFixedLength31(float.Parse(tbx.Text));
            }
        }

        private void SlowInterval32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSlowInterval32(float.Parse(tbx.Text));
            }
        }

        private void SlowInterval31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteSlowInterval31(float.Parse(tbx.Text));
            }
        }

        private void NeuInter32Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteNeuInter32(float.Parse(tbx.Text));
            }
        }

        private void NeuInter31Enter(object obj)
        {
            var tbx = obj as TextBox;
            if ("" != tbx.Text)
            {
                this.plcService.WriteNeuInter31(float.Parse(tbx.Text));
            }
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
