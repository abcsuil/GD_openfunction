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
        private bool btnLedLinerDrAuto;
        private bool btnLedLinerDrCtrg;
        private bool btnLedLinerDrMan;

        private readonly IPlcService plcService;

        // Properties
        public bool BtnLedLinerDrAuto
        {
            get { return btnLedLinerDrAuto; }
            set { SetProperty(ref btnLedLinerDrAuto, value); }
        }

        public bool BtnLedLinerDrCtrg
        {
            get { return btnLedLinerDrCtrg; }
            set { SetProperty(ref btnLedLinerDrCtrg, value); }
        }

        public bool BtnLedLinerDrMan
        {
            get { return btnLedLinerDrMan; }
            set { SetProperty(ref btnLedLinerDrMan, value); }
        }

        public DelegateCommand SetFlutingDrAutoOnCommand { get; private set; }
        public DelegateCommand SetFlutingDrAutoOffCommand { get; private set; }
        public DelegateCommand SetFlutingDrCtrgOnCommand { get; private set; }
        public DelegateCommand SetFlutingDrCtrgOffCommand { get; private set; }
        public DelegateCommand SetFlutingDrManOnCommand { get; private set; }
        public DelegateCommand SetFlutingDrManOffCommand { get; private set; }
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

            SetFlutingDrAutoOnCommand = new DelegateCommand(SetFlutingDrAutoOn);
            SetFlutingDrAutoOffCommand = new DelegateCommand(SetFlutingDrAutoOff);
            SetFlutingDrCtrgOnCommand = new DelegateCommand(SetFlutingDrCtrgOn);
            SetFlutingDrCtrgOffCommand = new DelegateCommand(SetFlutingDrCtrgOff);
            SetFlutingDrManOnCommand = new DelegateCommand(SetFlutingDrManOn);
            SetFlutingDrManOffCommand = new DelegateCommand(SetFlutingDrManOff);
            UpArrowOnCommand = new DelegateCommand(UpArrowOn);
            UpArrowOffCommand = new DelegateCommand(UpArrowOff);
            DownArrowOnCommand = new DelegateCommand(DownArrowOn);
            DownArrowOffCommand = new DelegateCommand(DownArrowOff);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            BtnLedLinerDrAuto = this.plcService.BtnLedLinerDrAuto;
            BtnLedLinerDrCtrg = this.plcService.BtnLedLinerDrCtrg;
            BtnLedLinerDrMan = this.plcService.BtnLedLinerDrMan;
        }

        private void SetFlutingDrAutoOn()
        {
            this.plcService.WriteSetFlutingDrAutoOn();
        }

        private void SetFlutingDrAutoOff()
        {
            this.plcService.WriteSetFlutingDrAutoOff();
        }

        private void SetFlutingDrCtrgOn()
        {
            this.plcService.WriteSetFlutingDrCtrgOn();
        }

        private void SetFlutingDrCtrgOff()
        {
            this.plcService.WriteSetFlutingDrCtrgOff();
        }

        private void SetFlutingDrManOn()
        {
            this.plcService.WriteSetLinerDrManOn();
        }

        private void SetFlutingDrManOff()
        {
            this.plcService.WriteSetLinerDrManOff();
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
