using ElApp.Core;
using ElApp.PlcService;
using System;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ServiceFuncViewModel : NavigationViewModel
    {
        // Fields
        private bool dI00;
        private bool dI01;
        private bool dI02;
        private bool dI03;
        private bool dI04;
        private bool dI05;
        private bool dI06;
        private bool dI07;
        private bool dI10;
        private bool dI11;
        private bool dI12;
        private bool dI13;
        private bool dI14;
        private bool dI15;
        private bool dI16;
        private bool dI17;
        private bool dI20;
        private bool dI21;
        private bool dQb6;
        private bool dQb7;
        private bool dQ00;
        private bool dQ01;
        private bool dQ02;
        private bool dQ03;
        private bool dQ04;
        private bool dQ05;
        private bool dQ06;
        private bool dQ07;
        private bool dQ10;
        private bool dQ11;
        private bool dQ12;
        private bool dQ13;
        private bool oneClickCalibLed;
        private float aIW16;
        private float aIW18;

        private readonly IPlcService plcService;


        // Proproties
        public bool DI00
        {
            get { return dI00; }
            set { SetProperty(ref dI00, value); }
        }

        public bool DI01
        {
            get { return dI01; }
            set { SetProperty(ref dI01, value); }
        }

        public bool DI02
        {
            get { return dI02; }
            set { SetProperty(ref dI02, value); }
        }

        public bool DI03
        {
            get { return dI03; }
            set { SetProperty(ref dI03, value); }
        }

        public bool DI04
        {
            get { return dI04; }
            set { SetProperty(ref dI04, value); }
        }

        public bool DI05
        {
            get { return dI05; }
            set { SetProperty(ref dI05, value); }
        }

        public bool DI06
        {
            get { return dI06; }
            set { SetProperty(ref dI06, value); }
        }

        public bool DI07
        {
            get { return dI07; }
            set { SetProperty(ref dI07, value); }
        }

        public bool DI10
        {
            get { return dI10; }
            set { SetProperty(ref dI10, value); }
        }

        public bool DI11
        {
            get { return dI11; }
            set { SetProperty(ref dI11, value); }
        }

        public bool DI12
        {
            get { return dI12; }
            set { SetProperty(ref dI12, value); }
        }

        public bool DI13
        {
            get { return dI13; }
            set { SetProperty(ref dI13, value); }
        }

        public bool DI14
        {
            get { return dI14; }
            set { SetProperty(ref dI14, value); }
        }

        public bool DI15
        {
            get { return dI15; }
            set { SetProperty(ref dI15, value); }
        }

        public bool DI16
        {
            get { return dI16; }
            set { SetProperty(ref dI16, value); }
        }

        public bool DI17
        {
            get { return dI17; }
            set { SetProperty(ref dI17, value); }
        }

        public bool DI20
        {
            get { return dI20; }
            set { SetProperty(ref dI20, value); }
        }

        public bool DI21
        {
            get { return dI21; }
            set { SetProperty(ref dI21, value); }
        }

        public bool DQb6
        {
            get { return dQb6; }
            set { SetProperty(ref dQb6, value); }
        }

        public bool DQb7
        {
            get { return dQb7; }
            set { SetProperty(ref dQb7, value); }
        }

        public bool DQ00
        {
            get { return dQ00; }
            set { SetProperty(ref dQ00, value); }
        }

        public bool DQ01
        {
            get { return dQ01; }
            set { SetProperty(ref dQ01, value); }
        }

        public bool DQ02
        {
            get { return dQ02; }
            set { SetProperty(ref dQ02, value); }
        }

        public bool DQ03
        {
            get { return dQ03; }
            set { SetProperty(ref dQ03, value); }
        }

        public bool DQ04
        {
            get { return dQ04; }
            set { SetProperty(ref dQ04, value); }
        }

        public bool DQ05
        {
            get { return dQ05; }
            set { SetProperty(ref dQ05, value); }
        }

        public bool DQ06
        {
            get { return dQ06; }
            set { SetProperty(ref dQ06, value); }
        }

        public bool DQ07
        {
            get { return dQ07; }
            set { SetProperty(ref dQ07, value); }
        }

        public bool DQ10
        {
            get { return dQ10; }
            set { SetProperty(ref dQ10, value); }
        }

        public bool DQ11
        {
            get { return dQ11; }
            set { SetProperty(ref dQ11, value); }
        }

        public bool DQ12
        {
            get { return dQ12; }
            set { SetProperty(ref dQ12, value); }
        }

        public bool DQ13
        {
            get { return dQ13; }
            set { SetProperty(ref dQ13, value); }
        }

        public bool OneClickCalibLed
        {
            get { return oneClickCalibLed; }
            set { SetProperty(ref oneClickCalibLed, value); }
        }

        public float AIW16
        {
            get { return aIW16; }
            set { SetProperty(ref aIW16, value); }
        }

        public float AIW18
        {
            get { return aIW18; }
            set { SetProperty(ref aIW18, value); }
        }


        // Ctor
        public ServiceFuncViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }


        // Funcitons
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            DI00 = this.plcService.DI00;
            DI01 = this.plcService.DI01;
            DI02 = this.plcService.DI02;
            DI03 = this.plcService.DI03;
            DI04 = this.plcService.DI04;
            DI05 = this.plcService.DI05;
            DI06 = this.plcService.DI06;
            DI07 = this.plcService.DI07;
            DI10 = this.plcService.DI10;
            DI11 = this.plcService.DI11;
            DI12 = this.plcService.DI12;
            DI13 = this.plcService.DI13;
            DI14 = this.plcService.DI14;
            DI15 = this.plcService.DI15;
            DI16 = this.plcService.DI16;
            DI17 = this.plcService.DI17;
            DI20 = this.plcService.DI20;
            DI21 = this.plcService.DI21;

            DQ00 = this.plcService.DQ00;
            DQ01 = this.plcService.DQ01;
            DQ02 = this.plcService.DQ02;
            DQ03 = this.plcService.DQ03;
            DQ04 = this.plcService.DQ04;
            DQ05 = this.plcService.DQ05;
            DQ06 = this.plcService.DQ06;
            DQ07 = this.plcService.DQ07;
            DQ10 = this.plcService.DQ10;
            DQ11 = this.plcService.DQ11;
            DQ12 = this.plcService.DQ12;
            DQ13 = this.plcService.DQ13;

            OneClickCalibLed = this.plcService.OneClickCalibLed;

            AIW16 = this.plcService.AIW16;
            AIW18 = this.plcService.AIW18;
        }
    }
}
