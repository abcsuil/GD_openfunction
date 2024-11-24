using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ElTracViewModel : NavigationViewModel
    {
        // Fields
        private bool btnLedDrAuto;
        private bool btnLedDrCtrg;
        private bool btnLedDrMan;
        private bool btnUpArrow;
        private bool btnDownArrow;
        private float flutingValue;
        private float linerValue;

        private readonly IPlcService plcService;


        // Properties
        public bool BtnLedDrAuto
        {
            get { return btnLedDrAuto; }
            set { SetProperty(ref btnLedDrAuto, value); }
        }

        public bool BtnLedDrCtrg
        {
            get { return btnLedDrCtrg; }
            set { SetProperty(ref btnLedDrCtrg, value); }
        }

        public bool BtnLedDrMan
        {
            get { return btnLedDrMan; }
            set { SetProperty(ref btnLedDrMan, value); }
        }

        public float FlutingValue
        {
            get { return flutingValue; }
            set { SetProperty(ref flutingValue, value); }
        }

        public float LinerValue
        {
            get { return linerValue; }
            set { SetProperty(ref linerValue, value); }
        }

        public DelegateCommand SetDrAutoOnCommand { get; private set; }
        public DelegateCommand SetDrAutoOffCommand { get; private set; }
        public DelegateCommand SetDrCtrgOnCommand { get; private set; }
        public DelegateCommand SetDrCtrgOffCommand { get; private set; }
        public DelegateCommand SetDrManOnCommand { get; private set; }
        public DelegateCommand SetDrManOffCommand { get; private set; }
        public DelegateCommand UpArrowOnCommand { get; private set; }
        public DelegateCommand UpArrowOffCommand { get; private set; }
        public DelegateCommand DownArrowOnCommand { get; private set; }
        public DelegateCommand DownArrowOffCommand { get; private set; }


        // Ctor
        public ElTracViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            SetDrAutoOnCommand = new DelegateCommand(SetDrAutoOn);
            SetDrAutoOffCommand = new DelegateCommand(SetDrAutoOff);
            SetDrCtrgOnCommand = new DelegateCommand(SetDrCtrgOn);
            SetDrCtrgOffCommand = new DelegateCommand(SetDrCtrgOff);
            SetDrManOnCommand = new DelegateCommand(SetDrManOn);
            SetDrManOffCommand = new DelegateCommand(SetDrManOff);
            UpArrowOnCommand = new DelegateCommand(UpArrowOn);
            UpArrowOffCommand = new DelegateCommand(UpArrowOff);
            DownArrowOnCommand = new DelegateCommand(DownArrowOn);
            DownArrowOffCommand = new DelegateCommand(DownArrowOff);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            BtnLedDrAuto = this.plcService.BtnLedDrAuto;
            BtnLedDrCtrg = this.plcService.BtnLedDrCtrg;
            BtnLedDrMan = this.plcService.BtnLedDrMan;
            FlutingValue = this.plcService.FlutingValue;
            LinerValue = this.plcService.LinerValue;
        }

        private void SetDrAutoOn()
        {
            this.plcService.WriteSetDrAutoOn();
        }

        private void SetDrAutoOff()
        {
            this.plcService.WriteSetDrAutoOff();
        }

        private void SetDrCtrgOn()
        {
            this.plcService.WriteSetDrCtrgOn();
        }

        private void SetDrCtrgOff()
        {
            this.plcService.WriteSetDrCtrgOff();
        }

        private void SetDrManOn()
        {
            this.plcService.WriteSetDrManOn();
        }

        private void SetDrManOff()
        {
            this.plcService.WriteSetDrManOff();
        }

        private void UpArrowOn()
        {
            this.plcService.WriteUpArrowOn();
        }

        private void UpArrowOff()
        {
            this.plcService.WriteUpArrowOff();
        }

        private void DownArrowOn()
        {
            this.plcService.WriteDownArrowOn();
        }

        private void DownArrowOff()
        {
            this.plcService.WriteDownArrowOff();
        }
    }
}
