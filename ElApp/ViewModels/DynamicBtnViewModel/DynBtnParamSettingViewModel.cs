using ElApp.Core;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ObjectiveC;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnParamSettingViewModel : NavigationViewModel
    {
        // Fields
        private readonly IRegionManager regionManager;


        // Ctor
        public DynBtnParamSettingViewModel(IRegionManager regionManager)
        {
            this.regionManager = regionManager;
        }


        // Functions
        public void OpenSensorSettingView(object sender, RoutedEventArgs eventArgs)
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "SensorSettingView");
        }

        public void OpenGlueDamSimView(object sender, RoutedEventArgs eventArgs)
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamSimView");
        }
    }
}
