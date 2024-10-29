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
    public class GlueDamSimViewModel : BindableBase, INavigationAware
    {
        // Fields
        private ushort opSidePlatePosSim;
        private ushort drSidePlatePosSim;
        private float flutingOpSideSensor;
        private float flutingDrSideSensor;
        private float linerOpSideSensor;
        private float linerDrSideSensor;
        private float cpOpSideSensor;
        private float cpDrSideSensor;
        private float contactPlateDrPos;
        private float contactPlateOpPos;
        private bool plateFuncSimulation;

        private readonly IPlcService plcService;


        // Properties
        public ushort OpSidePlatePosSim
        {
            get { return opSidePlatePosSim; }
            set { SetProperty(ref opSidePlatePosSim, value); }
        }

        public ushort DrSidePlatePosSim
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

        public float LinerOpSideSensor
        {
            get { return linerOpSideSensor; }
            set { SetProperty(ref linerOpSideSensor, value); }
        }

        public float LinerDrSideSensor
        {
            get { return linerDrSideSensor; }
            set { SetProperty(ref linerDrSideSensor, value); }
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

            this.PropertyChanged += OnPropertyChanged;
        }


        // Functions
        private async void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (nameof(PlateFuncSimulation) == e.PropertyName)
            {
                await this.plcService.WritePlateFuncSimulation(PlateFuncSimulation);
            }
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            OpSidePlatePosSim = this.plcService.OpSidePlatePosSim;
            DrSidePlatePosSim = this.plcService.DrSidePlatePosSim;
            FlutingOpSideSensor = this.plcService.FlutingOpSideSensor;
            FlutingDrSideSensor = this.plcService.FlutingDrSideSensor;
            LinerOpSideSensor = this.plcService.LinerOpSideSensor;
            LinerDrSideSensor = this.plcService.LinerDrSideSensor;
            CpOpSideSensor = this.plcService.CpOpSideSensor;
            CpDrSideSensor = this.plcService.CpDrSideSensor;
            ContactPlateDrPos = this.plcService.ContactPlateDrPos;
            ContactPlateOpPos = this.plcService.ContactPlateOpPos;
            PlateFuncSimulation = this.plcService.PlateFuncSimulation;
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
