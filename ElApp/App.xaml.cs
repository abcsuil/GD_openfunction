using ElApp.ViewModels;
using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using System.Configuration;
using System.Data;
using System.Printing;
using System.Windows;

namespace ElApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void RegisterTypes(IContainerRegistry services)
        {
            // Navigation injection
            services.RegisterForNavigation<WorkAreaAView, WorkAreaAViewModel>();
            services.RegisterForNavigation<WorkAreaBView>();

            services.RegisterForNavigation<DynamicBtnAView>();
            services.RegisterForNavigation<DynamicBtnBView>();
        }
    }

}
