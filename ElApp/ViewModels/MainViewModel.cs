using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly IRegionManager regionManager;

        public MainViewModel(IRegionManager regionManager)
        {
            this.regionManager = regionManager;

            this.regionManager.RegisterViewWithRegion("HeaderViewRegion", typeof(HeaderView));
            this.regionManager.RegisterViewWithRegion("WorkAreaViewRegion", typeof(WorkAreaAView));
            this.regionManager.RegisterViewWithRegion("DynamicBtnViewRegion",typeof(DynamicBtnAView));
            this.regionManager.RegisterViewWithRegion("StaticBtnViewRegion",typeof(StaticBtnView));
            this.regionManager.RegisterViewWithRegion("BtnHostViewRegion",typeof(BtnHostView));
        }
    }
}
