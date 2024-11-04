using ElApp.Core;
using ElApp.PlcService;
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


        // Ctor
        public ElTracViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            BtnLedLinerDrAuto = this.plcService.BtnLedLinerDrAuto;
            BtnLedLinerDrCtrg = this.plcService.BtnLedLinerDrCtrg;
            BtnLedLinerDrMan = this.plcService.BtnLedLinerDrMan;
        }

        private void WriteSetFlutingDr()
        {

        }
    }
}
