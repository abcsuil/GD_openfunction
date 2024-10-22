using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class GlueDamViewModel : NavigationViewModel
    {
        // Fields
        private bool group0CommStatus;
        private bool group1CommStatus;
        private float flutingOpSideSensor;
        private float flutingDrSideSensor;
        private float linerOpSideSensor;
        private float linerDrSideSensor;
        private float contactPlateOpPos;
        private float contactPlateDrPos;
        private float flutingWidth;
        private float linerWidth;
        private float opSideOffset;
        private float drSideOffset;
        private float glueGrooveWidth;
        private float cpOpSideSensor;
        private float cpDrSideSensor;

        private readonly IPlcService plcService;


        // Properties
        public bool Group0CommStatus
        {
            get { return group0CommStatus; }
            set { SetProperty(ref group0CommStatus, value); }
        }

        public bool Group1CommStatus
        {
            get { return group1CommStatus; }
            set { SetProperty(ref group1CommStatus, value); }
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

        public float ContactPlateOpPos
        {
            get { return contactPlateOpPos; }
            set { SetProperty(ref contactPlateOpPos, value); }
        }

        public float ContactPlateDrPos
        {
            get { return contactPlateDrPos; }
            set { SetProperty(ref contactPlateDrPos, value); }
        }

        public float FlutingWidth
        {
            get { return flutingWidth; }
            set { SetProperty(ref flutingWidth, value); }
        }

        public float LinerWidth
        {
            get { return linerWidth; }
            set { SetProperty(ref linerWidth, value); }
        }

        public float OpSideOffset
        {
            get { return opSideOffset; }
            set { SetProperty(ref opSideOffset, value); }
        }

        public float DrSideOffset
        {
            get { return drSideOffset; }
            set { SetProperty(ref drSideOffset, value); }
        }

        public float GlueGrooveWidth
        {
            get { return glueGrooveWidth; }
            set { SetProperty(ref glueGrooveWidth, value); }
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

        public DelegateCommand PressChangedOnCommand { get; private set; }
        public DelegateCommand PressChangedOffCommand { get; private set; }

        private string tb;
        public string TB
        {
            get { return tb; }
            set { SetProperty(ref tb, value); }
        }

        // Ctor
        public GlueDamViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            PressChangedOnCommand = new DelegateCommand(DrPlatePlusOn);
            PressChangedOffCommand = new DelegateCommand(DrPlatePlusOff);
        }

        private void DrPlatePlusOn()
        {
            TB = "123456";
        }

        private void DrPlatePlusOff()
        {
            TB = "654321";
        }

        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            Group0CommStatus = this.plcService.Group0CommStatus;
            Group1CommStatus = this.plcService.Group1CommStatus;
            FlutingOpSideSensor = this.plcService.FlutingOpSideSensor;
            FlutingDrSideSensor = this.plcService.FlutingDrSideSensor;
            LinerOpSideSensor = this.plcService.LinerOpSideSensor;
            LinerDrSideSensor = this.plcService.LinerDrSideSensor;
            ContactPlateOpPos = this.plcService.ContactPlateOpPos;
            ContactPlateDrPos = this.plcService.ContactPlateDrPos;
            FlutingWidth = this.plcService.FlutingWidth;
            LinerWidth = this.plcService.LinerWidth;
            OpSideOffset = this.plcService.OpSideOffset;
            DrSideOffset = this.plcService.DrSideOffset;
            GlueGrooveWidth = this.plcService.GlueGrooveWidth;
            CpOpSideSensor = this.plcService.CpOpSideSensor;
            CpDrSideSensor = this.plcService.CpDrSideSensor;
        }

    }
}
