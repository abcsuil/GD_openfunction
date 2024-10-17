using ElApp.PlcService;
using ElApp.Services;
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
            // Alarm
            services.Register<IAlarmEfWrite, AlarmSqliteEfWrite>();
            services.Register<IAlarmEfRead, AlarmSqliteEfRead>();
            services.RegisterSingleton<AlarmService>();

            // Plc Service injection
            services.RegisterSingleton<IPlcService, S7PlcService>();

            // Navigation injection
            services.RegisterForNavigation<WorkAreaAView>();
            services.RegisterForNavigation<WorkAreaBView>();
            services.RegisterForNavigation<ElTracView>();
            services.RegisterForNavigation<GlueDamView>();
            services.RegisterForNavigation<RealTimeAlarmView>();
            services.RegisterForNavigation<HistoricalAlarmView>();

            services.RegisterForNavigation<DynamicBtnAView>();
            services.RegisterForNavigation<DynamicBtnBView>();
        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();

            // WorkArea
            ViewModelLocationProvider.Register<GlueDamView, GlueDamViewModel>();
            ViewModelLocationProvider.Register<RealTimeAlarmView, RealTimeAlarmViewModel>();
            ViewModelLocationProvider.Register<HistoricalAlarmView, HistoricalAlarmViewModel>();
        }
    }

}
