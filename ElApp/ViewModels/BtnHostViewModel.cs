using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels
{
    public class BtnHostViewModel : BindableBase, INavigationAware
    {
        private readonly IRegionManager regionManager;
        


        public DelegateCommand OpenACommand { get; set; }
        public DelegateCommand OpenBCommand { get; set; }

        public BtnHostViewModel(IRegionManager regionManager)
        {
            OpenACommand = new DelegateCommand(OpenA);
            OpenBCommand = new DelegateCommand(OpenB);

            this.regionManager = regionManager;
        }

        private void OpenA()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "WorkAreaAView");
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnAView");
        }

        private void OpenB()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "WorkAreaBView",arg=>
            {
                
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView");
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
