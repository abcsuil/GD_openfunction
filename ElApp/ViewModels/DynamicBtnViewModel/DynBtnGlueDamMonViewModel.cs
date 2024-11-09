using ElApp.Core;
using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnGlueDamMonViewModel : NavigationViewModel
    {
        // Fields
        private readonly IRegionManager regionManager;


        // Properties
        public DelegateCommand OpenGlueDamMon2ViewCommand { get; private set; }
        public DelegateCommand OpenGlueDamMonRecViewCommand { get; private set; }


        // Ctor
        public DynBtnGlueDamMonViewModel(IRegionManager regionManager)
        {
            this.regionManager = regionManager;

            OpenGlueDamMon2ViewCommand = new DelegateCommand(OpenGlueDamMon2View);
            OpenGlueDamMonRecViewCommand = new DelegateCommand(OpenGlueDamMonRecView);
        }


        // Functions
        private void OpenGlueDamMon2View()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamMon2View");
            //this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnGlueDamMonView");
        }

        private void OpenGlueDamMonRecView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamMonRecView");
            //this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnGlueDamMonView");
        }
    }
}
