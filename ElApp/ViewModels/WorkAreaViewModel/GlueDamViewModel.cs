using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ObjectiveC;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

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

        public DelegateCommand DrPlatePlusOnOnCommand { get; private set; }
        public DelegateCommand DrPlatePlusOffCommand { get; private set; }


        // only for test
        public DelegateCommand<object> ChangeTbCommand { get; private set; }

        private string tb = "0";
        public string TB
        {
            get { return tb; }
            set { SetProperty(ref tb, value); }
        }

        System.Timers.Timer tf;

        // Ctor
        public GlueDamViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            DrPlatePlusOnOnCommand = new DelegateCommand(DrPlatePlusOn);
            DrPlatePlusOffCommand = new DelegateCommand(DrPlatePlusOff);
            ChangeTbCommand = new DelegateCommand<object>(ChangeTb);


            // only for test
            tf = new System.Timers.Timer();
            tf.Interval = 2000;
            tf.Elapsed += OnTimerElapsed;
            tf.Start();
        }
         
        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                tf.Stop();

                string? s = TB;
                StringBuilder sb =new StringBuilder();
                foreach (char c in s)
                {
                    if ((Convert.ToInt32(c) >= 48) && (Convert.ToInt32(c) <= 57))
                    {
                        sb.Append(c);
                    }
                }
                
                int n = 0;
                if (int.TryParse(sb.ToString(), out n))
                {
                    int number = Convert.ToInt32(sb.ToString());
                    number += 1;
                    TB = number.ToString() + "mm";
                }
            }
            finally
            {
                tf.Start();
            }
        }

        private void ChangeTb(object obj)
        {
            var tbx = obj as TextBox;
            TB = tbx.Text + "mm";
        }

        private void DrPlatePlusOn()
        {
            TB = "12";
        }

        private void DrPlatePlusOff()
        {
            TB = "65";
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
