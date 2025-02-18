using ElApp.Core;
using ElApp.PlcService;
using Prism.Commands;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class GlueDamMon2ViewModel : NavigationViewModel
    {
        // Fields
        private readonly IPlcService plcService;

        // Properties
        public DelegateCommand DrSidePlatePlusOnCommand { get; private set; }
        public DelegateCommand DrSidePlatePlusOffCommand { get; private set; }
        public DelegateCommand DrSidePlateMinusOnCommand { get; private set; }
        public DelegateCommand DrSidePlateMinusOffCommand { get; private set; }
        public DelegateCommand OpSidePlatePlusOnCommand { get; private set; }
        public DelegateCommand OpSidePlatePlusOffCommand { get; private set; }
        public DelegateCommand OpSidePlateMinusOnCommand { get; private set; }
        public DelegateCommand OpSidePlateMinusOffCommand { get; private set; }

        // Ctor
        public GlueDamMon2ViewModel(IPlcService plcService)
        {
            this.plcService = plcService;

            DrSidePlatePlusOnCommand = new DelegateCommand(DrSidePlatePlusOn);
            DrSidePlatePlusOffCommand = new DelegateCommand(DrSidePlatePlusOff);
            DrSidePlateMinusOnCommand = new DelegateCommand(DrSidePlateMinusOn);
            DrSidePlateMinusOffCommand = new DelegateCommand(DrSidePlateMinusOff);

            OpSidePlatePlusOnCommand = new DelegateCommand(OpSidePlatePlusOn);
            OpSidePlatePlusOffCommand = new DelegateCommand(OpSidePlatePlusOff);
            OpSidePlateMinusOnCommand = new DelegateCommand(OpSidePlateMinusOn);
            OpSidePlateMinusOffCommand = new DelegateCommand(OpSidePlateMinusOff);
        }

        // Functions
        private void DrSidePlatePlusOn()
        {
            this.plcService.WriteDrSidePlatePlusOn();
        }

        private void DrSidePlatePlusOff()
        {
            this.plcService.WriteDrSidePlatePlusOff();
        }

        private void DrSidePlateMinusOn()
        {
            this.plcService.WriteDrSidePlateMinusOn();
        }

        private void DrSidePlateMinusOff()
        {
            this.plcService.WriteDrSidePlateMinusOff();
        }

        private void OpSidePlatePlusOn()
        {
            this.plcService.WriteOpSidePlatePlusOn();
        }

        private void OpSidePlatePlusOff()
        {
            this.plcService.WriteOpSidePlatePlusOff();
        }

        private void OpSidePlateMinusOn()
        {
            this.plcService.WriteOpSidePlateMinusOn();
        }

        private void OpSidePlateMinusOff()
        {
            this.plcService.WriteOpSidePlateMinusOff();
        }
    }
}
