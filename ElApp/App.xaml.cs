using ElApp.PlcService;
using ElApp.ViewModels.WorkAreaViewModel;
using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Mvvm;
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
            // Plc Service injection
            services.RegisterSingleton<IPlcService, S7PlcService>();

            // Navigation injection
            services.RegisterForNavigation<WorkAreaAView>();
            services.RegisterForNavigation<WorkAreaBView>();
            services.RegisterForNavigation<ElTracView>();
            services.RegisterForNavigation<GlueDamView>();

            services.RegisterForNavigation<DynamicBtnAView>();
            services.RegisterForNavigation<DynamicBtnBView>();

        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            ViewModelLocationProvider.Register<GlueDamView,GlueDamViewModel>();
        }
    }

}
