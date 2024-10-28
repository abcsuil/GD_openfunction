using ElApp.Core;
using ElApp.PlcService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class GlueDamSimViewModel : NavigationViewModel
    {
        // Fields
        private float opSidePlatePosSim;
        private float drSidePlatePosSim;
        private float flutingOpSideSensor;
        private float flutingDrSideSensor;
        private float cpOpSideSensor;
        private float cpDrSideSensor;
        private float contactPlateDrPos;
        private float contactPlateOpPos;
        private bool plateFuncSimulation;

        private readonly IPlcService plcService;


        // Properties
        public float OpSidePlatePosSim
        {
            get { return opSidePlatePosSim; }
            set { SetProperty(ref opSidePlatePosSim, value); }
        }

        public float DrSidePlatePosSim
        {
            get { return drSidePlatePosSim; }
            set { SetProperty(ref drSidePlatePosSim, value); }
        }

        public float FlutingOpSideSensor
        {
            get { return flutingOpSideSensor; }
            set { SetProperty(ref flutingOpSideSensor, value); }
        }

        public float FlutingDrSideSensor
        {
            get { return flutingDrSideSensor; }
            set { SetProperty(ref flutingDrSideSensor, value); }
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

        public float ContactPlateDrPos
        {
            get { return contactPlateDrPos; }
            set { SetProperty(ref contactPlateDrPos, value); }
        }

        public float ContactPlateOpPos
        {
            get { return contactPlateDrPos; }
            set { SetProperty(ref contactPlateDrPos, value); }
        }

        public bool PlateFuncSimulation
        {
            get { return plateFuncSimulation; }
            set { SetProperty(ref plateFuncSimulation, value); }
        }


        // Ctor
        public GlueDamSimViewModel(IPlcService plcService)
        {
            this.plcService = plcService;
        }
    }
}
