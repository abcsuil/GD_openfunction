using ElApp.PlcService;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ParamSetting2ViewModel : BindableBase, INavigationAware
    {
        // Fields
        private readonly IPlcService plcService;
        private readonly IRegionManager regionManager;

        private ushort flutingSensorSendToPlc;
        private ushort linearSensorSendToPlc;
        private ushort flutingSensorRecvFromPlc;
        private ushort linearSensorRecvFromPlc;
        private float flutingOpSensorPos;
        private float flutingDrSensorPos;
        private float linearOpSensorPos;
        private float linearDrSensorPos;


        // Properties
        public ushort FlutingSensorSendToPlc
        {
            get { return flutingSensorSendToPlc; }
            set { SetProperty(ref flutingSensorSendToPlc, value); }
        }

        public ushort LinearSensorSendToPlc
        {
            get { return linearSensorSendToPlc; }
            set { SetProperty(ref linearSensorSendToPlc, value); }
        }

        public ushort FlutingSensorRecvFromPlc
        {
            get { return flutingSensorRecvFromPlc; }
            set { SetProperty(ref flutingSensorRecvFromPlc, value); }
        }

        public ushort LinearSensorRecvFromPlc
        {
            get { return linearSensorRecvFromPlc; }
            set { SetProperty(ref linearSensorRecvFromPlc, value); }
        }

        public float FlutingOpSensorPos
        {
            get { return flutingOpSensorPos; }
            set { SetProperty(ref flutingOpSensorPos, value); }
        }
        public float FlutingDrSensorPos
        {
            get { return flutingDrSensorPos; }
            set { SetProperty(ref flutingDrSensorPos, value); }
        }

        public float LinearOpSensorPos
        {
            get { return linearOpSensorPos; }
            set { SetProperty(ref linearOpSensorPos, value); }
        }

        public float LinearDrSensorPos
        {
            get { return linearDrSensorPos; }
            set { SetProperty(ref linearDrSensorPos, value); }
        }


        public DelegateCommand OpenParamSettingViewCommand { get; private set; }
        public DelegateCommand CommResetOnCommand { get; private set; }
        public DelegateCommand CommResetOffCommand { get; private set; }


        // Ctor
        public ParamSetting2ViewModel(IRegionManager regionManager, IPlcService plcService)
        {
            this.regionManager = regionManager;
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            OpenParamSettingViewCommand = new DelegateCommand(OpenParamSettingView);
            CommResetOnCommand = new DelegateCommand(CommResetOn);
            CommResetOffCommand = new DelegateCommand(CommResetOff);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            FlutingSensorSendToPlc = this.plcService.FlutingSensorSendToPlc;
            LinearSensorSendToPlc = this.plcService.LinearSensorSendToPlc;
            FlutingSensorRecvFromPlc = this.plcService.FlutingSensorRecvFromPlc;
            LinearSensorRecvFromPlc = this.plcService.LinearSensorRecvFromPlc;
            FlutingOpSensorPos = this.plcService.FlutingOpSensorPos;
            FlutingDrSensorPos = this.plcService.FlutingDrSensorPos;
            LinearOpSensorPos = this.plcService.LinearOpSensorPos;
            LinearDrSensorPos = this.plcService.LinearDrSensorPos;
        }

        private void CommResetOn()
        {
            this.plcService.WriteCommReset(true);
        }

        private void CommResetOff()
        {
            this.plcService.WriteCommReset(false);
        }

        private void OpenParamSettingView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ParamSettingView");
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
        }
    }
}
