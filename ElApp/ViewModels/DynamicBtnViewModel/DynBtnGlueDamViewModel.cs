using ElApp.Core;
using ElApp.PlcService;
using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnGlueDamViewModel : NavigationViewModel
    {
        // Fields
        private bool oneClickCalibLed;
        private bool popUp;

        private readonly IPlcService plcService;
        private readonly IEventAggregator eventAggregator;


        // Properties
        public bool OneClickCalibLed
        {
            get { return oneClickCalibLed; }
            set { SetProperty(ref oneClickCalibLed, value); }
        }

        public bool PopUp
        {
            get { return popUp; }
            set { SetProperty(ref popUp, value); }
        }

        public DelegateCommand OneClickCalibOnCommand { get; private set; }
        public DelegateCommand OneClickCalibOffCommand { get; private set; }


        // Ctor
        public DynBtnGlueDamViewModel(IPlcService plcService, IEventAggregator eventAggregator)
        {
            this.plcService = plcService;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<PopUpEvent>().Subscribe(PopUpOn, arg => arg.Code == 100);
            this.eventAggregator.GetEvent<PopUpEvent>().Subscribe(PopUpOff, arg => arg.Code == 101);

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
            this.plcService.WriteOneClickCalibOn();
        }

        private void OneClickCalibOff()
        {
            this.plcService.WriteOneClickCalibOff();
        }

        private void PopUpOn(PopUpModel model)
        {
            PopUp = true;
        }

        private void PopUpOff(PopUpModel model)
        {
            PopUp = false;
        }
    }
}
