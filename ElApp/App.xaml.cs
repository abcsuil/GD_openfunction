using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Services.MsgBox;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using ElApp.ViewModels;
using ElApp.ViewModels.DynamicBtnViewModel;
using ElApp.ViewModels.WorkAreaViewModel;
using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using HandyControl.Tools;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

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

        protected override void OnInitialized()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string language = config.AppSettings.Settings["language"].Value;

            // Fix handy's effect on languge switch of datepicker control
            if ("en-US" == language)
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
                ConfigHelper.Instance.SetLang("en");
            }
            else if("zh-CN"== language)
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
                ConfigHelper.Instance.SetLang("zh-cn");
            }
            else
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
                ConfigHelper.Instance.SetLang("en");
            }

            //
            ElApp.Resources.ResourceExtension.Instance.CurrentCulture = language;

            base.OnInitialized();
        }

        protected override void RegisterTypes(IContainerRegistry services)
        {
            // MessageBox Injection
            services.Register<IMessageBox, Services.MsgBox.MessageBox>();

            // AlarmService Injection
            services.Register<IAlarmDbWrite, AlarmSQLiteDbWrite>();
            services.Register<IAlarmDbRead, AlarmSQLiteDbRead>();
            services.RegisterSingleton<AlarmService>();

            // UserMgtSevice Injection
            services.Register<IUserDB, UserSQLiteDB>();
            services.RegisterSingleton<UserMgt>();

            services.RegisterSingleton<LoginService>();
            services.Register<UserMgtService>();

            // Plc Service injection
            services.RegisterSingleton<IPlcService, S7PlcService>();

            // Navigation injection
            services.RegisterForNavigation<WorkAreaAView>();
            services.RegisterForNavigation<WorkAreaBView>();

            services.RegisterForNavigation<ElTracView>();
            services.RegisterForNavigation<GlueDamView>();
            services.RegisterForNavigation<ParamSettingView>();
            services.RegisterForNavigation<ParamSetting2View>();
            services.RegisterForNavigation<SensorSettingView>();
            services.RegisterForNavigation<GlueDamSimView>();
            services.RegisterForNavigation<ServiceFuncView>();
            services.RegisterForNavigation<ServiceFuncTrendView>();
            services.RegisterForNavigation<GlueDamMonView>();
            services.RegisterForNavigation<GlueDamMon2View>();
            services.RegisterForNavigation<GlueDamMonRecView>();
            services.RegisterForNavigation<RealTimeAlarmView>();
            services.RegisterForNavigation<HistoricalAlarmView>();
            services.RegisterForNavigation<UserMgtView>();

            services.RegisterForNavigation<DynamicBtnAView>();
            services.RegisterForNavigation<DynamicBtnBView>();
            services.RegisterForNavigation<DynBtnParamSettingView>();
            services.RegisterForNavigation<DynBtnGlueDamView>();
            services.RegisterForNavigation<DynBtnGlueDamMonView>();
            services.RegisterForNavigation<DynBtnServiceFuncView>();

            // Dialog injection
            services.RegisterDialog<LoginView, LoginViewModel>("Login");
            services.RegisterDialog<LanguageView, LanguageViewModel>("Language");
        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();

            // WorkArea in non-default folder has to be inject here manully
            ViewModelLocationProvider.Register<ElTracView, ElTracViewModel>();
            ViewModelLocationProvider.Register<GlueDamView, GlueDamViewModel>();
            ViewModelLocationProvider.Register<ParamSettingView, ParamSettingViewModel>();
            ViewModelLocationProvider.Register<ParamSetting2View, ParamSetting2ViewModel>();
            ViewModelLocationProvider.Register<SensorSettingView, SensorSettingViewModel>();
            ViewModelLocationProvider.Register<GlueDamSimView, GlueDamSimViewModel>();
            ViewModelLocationProvider.Register<ServiceFuncView, ServiceFuncViewModel>();
            ViewModelLocationProvider.Register<ServiceFuncTrendView, ServiceFuncTrendViewModel>();
            ViewModelLocationProvider.Register<UserMgtView, UserMgtViewModel>();
            ViewModelLocationProvider.Register<GlueDamMonView, GlueDamMonViewModel>();
            ViewModelLocationProvider.Register<GlueDamMon2View, GlueDamMon2ViewModel>();
            ViewModelLocationProvider.Register<GlueDamMonRecView, GlueDamMonRecViewModel>();
            ViewModelLocationProvider.Register<RealTimeAlarmView, RealTimeAlarmViewModel>();
            ViewModelLocationProvider.Register<HistoricalAlarmView, HistoricalAlarmViewModel>();

            // Dynamic Btn Area in non-default folder has to be inject here manually
            ViewModelLocationProvider.Register<DynamicBtnAView, DynamicBtnAViewModel>();
            ViewModelLocationProvider.Register<DynamicBtnBView, DynamicBtnBViewModel>();
            ViewModelLocationProvider.Register<DynBtnParamSettingView, DynBtnParamSettingViewModel>();
            ViewModelLocationProvider.Register<DynBtnGlueDamView, DynBtnGlueDamViewModel>();
            ViewModelLocationProvider.Register<DynBtnGlueDamMonView, DynBtnGlueDamMonViewModel>();
            ViewModelLocationProvider.Register<DynBtnServiceFuncView, DynBtnServiceFuncViewModel>();
        }
    }
}
