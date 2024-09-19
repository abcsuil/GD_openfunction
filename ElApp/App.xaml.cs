using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using Prism.DryIoc;
using Prism.Ioc;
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
            services.RegisterForNavigation<WorkAreaAView>();
            services.RegisterForNavigation<WorkAreaBView>();
            services.RegisterForNavigation<ElTracView>();

            services.RegisterForNavigation<DynamicBtnAView>();
            services.RegisterForNavigation<DynamicBtnBView>();
        }
    }

}
