using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using S7.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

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
        private readonly object opValueLock = new object();
        private readonly object drValueLock = new object();


        // Properties
        public ushort OpSidePlatePosSim
        {
            get { return opSidePlatePosSim; }
            set
            {
                opSidePlatePosSim = value;
                RaisePropertyChanged();
                lock (opValueLock)
                {
                    Monitor.PulseAll(opValueLock);
                }
                Task.Run(() =>
                {
                    lock (opValueLock)
                    {
                        if (!Monitor.Wait(opValueLock, 1000))
                        {
                            this.plcService.WriteOpSidePlatePosSim(value);
                        }
                    }
                });
            }
        }

        public ushort DrSidePlatePosSim
        {
            get { return drSidePlatePosSim; }
            set
            {
                drSidePlatePosSim = value;
                RaisePropertyChanged();
                lock (drValueLock)
                {
                    Monitor.PulseAll(drValueLock);
                }
                Task.Run(() =>
                {
                    lock (drValueLock)
                    {
                        if (!Monitor.Wait(drValueLock, 1000))
                        {
                            this.plcService.WriteDrSidePlatePosSim(value);
                        }
                    }
                });
            }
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
            get { return contactPlateOpPos; }
            set { SetProperty(ref contactPlateOpPos, value); }
        }

        public bool PlateFuncSimulation
        {
            get { return plateFuncSimulation; }
            set { SetProperty(ref plateFuncSimulation, value); }
        }

        public DelegateCommand DrSideSimPlusOnCommand { get; private set; }
        public DelegateCommand DrSideSimPlusOffCommand { get; private set; }
        public DelegateCommand DrSideSimMinusOnCommand { get; private set; }
        public DelegateCommand DrSideSimMinusOffCommand { get; private set; }
        public DelegateCommand OpSideSimPlusOnCommand { get; private set; }
        public DelegateCommand OpSideSimPlusOffCommand { get; private set; }
        public DelegateCommand OpSideSimMinusOnCommand { get; private set; }
        public DelegateCommand OpSideSimMinusOffCommand { get; private set; }


        // Ctor
        public GlueDamSimViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            this.PropertyChanged += OnPropertyChanged;

            DrSideSimPlusOnCommand = new DelegateCommand(DrSideSimPlusOn);
            DrSideSimPlusOffCommand = new DelegateCommand(DrSideSimPlusOff);
            DrSideSimMinusOnCommand = new DelegateCommand(DrSideSimMinusOn);
            DrSideSimMinusOffCommand = new DelegateCommand(DrSideSimMinusOff);

            OpSideSimPlusOnCommand = new DelegateCommand(OpSideSimPlusOn);
            OpSideSimPlusOffCommand = new DelegateCommand(OpSideSimPlusOff);
            OpSideSimMinusOnCommand = new DelegateCommand(OpSideSimMinusOn);
            OpSideSimMinusOffCommand = new DelegateCommand(OpSideSimMinusOff);
        }
        

        // Functions
        private async void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (nameof(PlateFuncSimulation) == e.PropertyName)
            {
                await this.plcService.WritePlateFuncSimulation(PlateFuncSimulation);
            }
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            FlutingOpSideSensor = this.plcService.FlutingOpSideSensor;
            FlutingDrSideSensor = this.plcService.FlutingDrSideSensor;
            LinerOpSideSensor = this.plcService.LinerOpSideSensor;
            LinerDrSideSensor = this.plcService.LinerDrSideSensor;
            CpOpSideSensor = this.plcService.CpOpSideSensor;
            CpDrSideSensor = this.plcService.CpDrSideSensor;
            ContactPlateDrPos = this.plcService.ContactPlateDrPos;
            ContactPlateOpPos = this.plcService.ContactPlateOpPos;
        }

        private void DrSideSimPlusOn()
        {
            //this.plcService.WriteDrSideSimPlus(true);
            this.plcService.WriteDrSidePlatePlus(true);
        }

        private void DrSideSimPlusOff()
        {
            //this.plcService.WriteDrSideSimPlus(false);
            this.plcService.WriteDrSidePlatePlus(false);
        }

        private void DrSideSimMinusOn()
        {
            //this.plcService.WriteDrSideSimMinus(true);
            this.plcService.WriteDrSidePlateMinus(true);
        }

        private void DrSideSimMinusOff()
        {
            //this.plcService.WriteDrSideSimMinus(false);
            this.plcService.WriteDrSidePlateMinus(false);
        }

        private void OpSideSimPlusOn()
        {
            //this.plcService.WriteOpSideSimPlus(true);
            this.plcService.WriteOpSidePlatePlus(true);
        }

        private void OpSideSimPlusOff()
        {
            //this.plcService.WriteOpSideSimPlus(false);
            this.plcService.WriteOpSidePlatePlus(false);
        }

        private void OpSideSimMinusOn()
        {
            //this.plcService.WriteOpSideSimMinus(true);
            this.plcService.WriteOpSidePlateMinus(true);
        }

        private void OpSideSimMinusOff()
        {
            //this.plcService.WriteOpSideSimMinus(false);
            this.plcService.WriteOpSidePlateMinus(false);
        }


        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            OpSidePlatePosSim = this.plcService.OpSidePlatePosSim;
            DrSidePlatePosSim = this.plcService.DrSidePlatePosSim;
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
