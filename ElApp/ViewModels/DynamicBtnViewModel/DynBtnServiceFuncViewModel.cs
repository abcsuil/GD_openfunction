using ElApp.Core;
using Prism.Commands;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnServiceFuncViewModel : NavigationViewModel
    {
        // Fields
        private readonly IRegionManager regionManager;


        // Properties
        public DelegateCommand OpenServiceFuncTrendViewCommand { get; private set; }


        // Ctor
        public DynBtnServiceFuncViewModel(IRegionManager regionManager)
        {
            this.regionManager = regionManager;

            OpenServiceFuncTrendViewCommand = new DelegateCommand(OpenServiceFuncTrendView);
        }


        // Functions
        private void OpenServiceFuncTrendView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ServiceFuncTrendView");
        }
    }
}
