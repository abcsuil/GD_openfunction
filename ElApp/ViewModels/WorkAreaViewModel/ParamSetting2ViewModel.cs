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


        // Properties
        public DelegateCommand OpenParamSettingViewCommand { get; private set; }


        // Ctor
        public ParamSetting2ViewModel(IRegionManager regionManager, IPlcService plcService)
        {
            this.regionManager = regionManager;
            this.plcService = plcService;

            OpenParamSettingViewCommand = new DelegateCommand(OpenParamSettingView);
        }


        // Functions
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
