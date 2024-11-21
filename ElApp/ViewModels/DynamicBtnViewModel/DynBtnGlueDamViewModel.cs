using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnGlueDamViewModel : NavigationViewModel
    {
        // Fields
        private bool oneClickCalibLed;

        private readonly IPlcService plcService;


        // Properties
        public bool OneClickCalibLed
        {
            get { return oneClickCalibLed; }
            set { SetProperty(ref oneClickCalibLed, value); }
        }

        public DelegateCommand OneClickCalibOnCommand { get; private set; }
        public DelegateCommand OneClickCalibOffCommand { get; private set; }


        // Ctor
        public DynBtnGlueDamViewModel(IPlcService plcService)
        {
            this.plcService = plcService;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            OneClickCalibOnCommand = new DelegateCommand(OneClickCalibOn);
            OneClickCalibOffCommand = new DelegateCommand(OneClickCalibOff);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            OneClickCalibLed = plcService.OneClickCalibLed;
        }

        private void OneClickCalibOn()
        {
            this.plcService.WriteOneClickCalib(true);
        }

        private void OneClickCalibOff()
        {
            this.plcService.WriteOneClickCalib(false);
        }
    }
}
