using ElApp.Core;
using ElApp.PlcService;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation.Regions;
using System;
using System.Configuration;
using System.Timers;
using System.Windows;

namespace ElApp.ViewModels
{
    public class BtnHostViewModel : NavigationViewModel
    {
        // Fields
        private bool isVisElTracView;
        private bool isVisGlueDamView;
        private bool isVisParamSettingView;
        private bool isVisServiceFuncView;
        private bool isVisUserMgtView;
        private bool isVisGlueDamMonView;
        private bool isVisRealTimeAlarmView;
        private bool isVisHistoricalAlarmView;
        private bool btnLedDrAuto;
        private bool btnLedDrCtrg;
        private bool btnLedDrMan;
        private bool popUp;
        private bool btnLedElCusMode;

        private readonly IRegionManager regionManager;
        private readonly IPlcService plcService;
        private readonly IEventAggregator eventAggregator;

        private IRegionNavigationJournal workAreaRegionJournal = default!;
        private IRegionNavigationJournal dynamicBtnRegionJounal = default!;

        private readonly System.Timers.Timer monitorBtnTimer;


        // Properties
        public bool IsVisElTracView
        {
            get { return isVisElTracView; }
            set { SetProperty(ref isVisElTracView, value); }
        }

        public bool IsVisGlueDamView
        {
            get { return isVisGlueDamView; }
            set { SetProperty(ref isVisGlueDamView, value); }
        }

        public bool IsVisParamSettingView
        {
            get { return isVisParamSettingView; }
            set { SetProperty(ref isVisParamSettingView, value); }
        }

        public bool IsVisServiceFuncView
        {
            get { return isVisServiceFuncView; }
            set { SetProperty(ref isVisServiceFuncView, value); }
        }

        public bool IsVisUserMgtView
        {
            get { return isVisUserMgtView; }
            set { SetProperty(ref isVisUserMgtView, value); }
        }

        public bool IsVisGlueDamMonView
        {
            get { return isVisGlueDamMonView; }
            set { SetProperty(ref isVisGlueDamMonView, value); }
        }

        public bool IsVisRealTimeAlarmView
        {
            get { return isVisRealTimeAlarmView; }
            set { SetProperty(ref isVisRealTimeAlarmView, value); }
        }

        public bool IsVisHistoricalAlarmView
        {
            get { return isVisHistoricalAlarmView; }
            set { SetProperty(ref isVisHistoricalAlarmView, value); }
        }

        public bool BtnLedDrAuto
        {
            get { return btnLedDrAuto; }
            set { SetProperty(ref btnLedDrAuto, value); }
        }

        public bool BtnLedDrCtrg
        {
            get { return btnLedDrCtrg; }
            set { SetProperty(ref btnLedDrCtrg, value); }
        }

        public bool BtnLedDrMan
        {
            get { return btnLedDrMan; }
            set { SetProperty(ref btnLedDrMan, value); }
        }

        public bool PopUp
        {
            get { return popUp; }
            set { SetProperty(ref popUp, value); }
        }

        public bool BtnLedElCusMode
        {
            get { return btnLedElCusMode; }
            set { SetProperty(ref btnLedElCusMode, value); }
        }

        public DelegateCommand OpenElTracViewCommand { get; private set; }
        public DelegateCommand OpenGlueDamViewCommand { get; private set; }
        public DelegateCommand OpenParamSettingViewCommand { get; private set; }
        public DelegateCommand OpenServiceFuncViewCommand { get; private set; }
        public DelegateCommand OpenUserMgtViewCommand { get; private set; }
        public DelegateCommand OpenGlueDamMonViewCommand { get; private set; }
        public DelegateCommand OpenRealTimeAlarmViewCommand { get; private set; }
        public DelegateCommand OpenHistoricalAlarmViewCommand { get; private set; }
        public DelegateCommand SetDrAutoOnCommand { get; private set; }
        public DelegateCommand SetDrAutoOffCommand { get; private set; }
        public DelegateCommand SetDrCtrgOnCommand { get; private set; }
        public DelegateCommand SetDrCtrgOffCommand { get; private set; }
        public DelegateCommand SetDrManOnCommand { get; private set; }
        public DelegateCommand SetDrManOffCommand { get; private set; }


        // Ctor
        public BtnHostViewModel(IRegionManager regionManager, IPlcService plcService, IEventAggregator eventAggregator)
        {
            this.regionManager = regionManager;

            this.plcService = plcService;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            this.eventAggregator = eventAggregator;

            this.eventAggregator.GetEvent<MessageEvent>().Subscribe(Next, arg => arg.Code == 200);
            this.eventAggregator.GetEvent<MessageEvent>().Subscribe(Back, arg => arg.Code == 201);
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LoginEvent, arg => arg.Code == 300);
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LogoutEvent, arg => arg.Code == 301);
            this.eventAggregator.GetEvent<PopUpEvent>().Subscribe(PopUpOn, arg => arg.Code == 100);
            this.eventAggregator.GetEvent<PopUpEvent>().Subscribe(PopUpOff, arg => arg.Code == 101);

            OpenElTracViewCommand = new DelegateCommand(OpenElTracView);
            OpenGlueDamViewCommand = new DelegateCommand(OpenGlueDamView);
            OpenParamSettingViewCommand = new DelegateCommand(OpenParamSettingView);
            OpenServiceFuncViewCommand = new DelegateCommand(OpenServiceFuncView);
            OpenUserMgtViewCommand = new DelegateCommand(OpenUserMgtViewView);
            OpenGlueDamMonViewCommand = new DelegateCommand(OpenGlueDamMonView);
            OpenRealTimeAlarmViewCommand = new DelegateCommand(OpenRealTimeAlarmView);
            OpenHistoricalAlarmViewCommand = new DelegateCommand(OpenHistoricalAlarmView);
            SetDrAutoOnCommand = new DelegateCommand(SetDrAutoOn);
            SetDrAutoOffCommand = new DelegateCommand(SetDrAutoOff);
            SetDrCtrgOnCommand = new DelegateCommand(SetDrCtrgOn);
            SetDrCtrgOffCommand = new DelegateCommand(SetDrCtrgOff);
            SetDrManOnCommand = new DelegateCommand(SetDrManOn);
            SetDrManOffCommand = new DelegateCommand(SetDrManOff);

            monitorBtnTimer = new System.Timers.Timer();
            monitorBtnTimer.Elapsed += MonitorBtnTimerElapsed;
            monitorBtnTimer.AutoReset = false;

            InitializeButtonVisibility();
        }


        // Functions
        private void InitializeButtonVisibility()
        {
            var delayStr = ConfigurationManager.AppSettings["monitorbtndelay"];
            if (int.TryParse(delayStr, out int delaySeconds) && delaySeconds > 0)
            {
                IsVisGlueDamMonView = false;

                monitorBtnTimer.Interval = delaySeconds * 1000;
                monitorBtnTimer.Start();
            }
            else
            {
                IsVisGlueDamMonView = true;
            }

                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var loginRequired = config.AppSettings.Settings["loginreqd"]?.Value;

            if (int.TryParse(loginRequired, out int result) && result > 0)
            {
                IsVisElTracView = true;
                IsVisGlueDamView = true;
                IsVisParamSettingView = false;
                IsVisServiceFuncView = false;
                IsVisUserMgtView = false;
                //IsVisGlueDamMonView = true;
                IsVisRealTimeAlarmView = true;
                IsVisHistoricalAlarmView = false;
            }
            else
            {
                IsVisElTracView = true;
                IsVisGlueDamView = true;
                IsVisParamSettingView = true;
                IsVisServiceFuncView = true;
                IsVisUserMgtView = true;
                //IsVisGlueDamMonView = true;
                IsVisRealTimeAlarmView = true;
                IsVisHistoricalAlarmView = true;
            }
        }

        private void MonitorBtnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                IsVisGlueDamMonView = true;
            });
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            BtnLedDrAuto = this.plcService.BtnLedDrAuto;
            BtnLedDrCtrg = this.plcService.BtnLedDrCtrg;
            BtnLedDrMan = this.plcService.BtnLedDrMan;
            BtnLedElCusMode = this.plcService.BtnLedElCusMode;
        }

        private void Next(MessageModel model)
        {
            if (workAreaRegionJournal != null
                && workAreaRegionJournal.CanGoForward
                && dynamicBtnRegionJounal.CanGoForward)
            {
                workAreaRegionJournal.GoForward();
                dynamicBtnRegionJounal.GoForward();
            }
        }

        private void Back(MessageModel model)
        {
            if (workAreaRegionJournal != null
                && workAreaRegionJournal.CanGoBack
                && dynamicBtnRegionJounal.CanGoBack)
            {
                workAreaRegionJournal.GoBack();
                dynamicBtnRegionJounal.GoBack();
            }
        }

        private void OpenElTracView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ElTracView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnAView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenGlueDamView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnGlueDamView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenParamSettingView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ParamSettingView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnParamSettingView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenServiceFuncView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "ServiceFuncView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnServiceFuncView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenUserMgtViewView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "UserMgtView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenGlueDamMonView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamMonView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynBtnGlueDamMonView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenRealTimeAlarmView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "RealTimeAlarmView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenHistoricalAlarmView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "HistoricalAlarmView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void LoginEvent(LoginMsgModel model)
        {
            switch (model.Role)
            {
                case (int)Role.Administrator:
                    IsVisElTracView = true;
                    IsVisGlueDamView = true;
                    IsVisParamSettingView = true;
                    IsVisServiceFuncView = true;
                    IsVisUserMgtView = true;
                    //IsVisGlueDamMonView = true;
                    IsVisRealTimeAlarmView = true;
                    IsVisHistoricalAlarmView = true;
                    break;

                case (int)Role.Technician:
                    IsVisElTracView = true;
                    IsVisGlueDamView = true;
                    IsVisParamSettingView = true;
                    IsVisServiceFuncView = false;
                    IsVisUserMgtView = false;
                    //IsVisGlueDamMonView = true;
                    IsVisRealTimeAlarmView = true;
                    IsVisHistoricalAlarmView = true;
                    break;

                case (int)Role.Operator:
                    IsVisElTracView = true;
                    IsVisGlueDamView = true;
                    IsVisParamSettingView = false;
                    IsVisServiceFuncView = false;
                    IsVisUserMgtView = false;
                    //IsVisGlueDamMonView = true;
                    IsVisRealTimeAlarmView = true;
                    IsVisHistoricalAlarmView = false;
                    break;

                default:
                    IsVisElTracView = true;
                    IsVisGlueDamView = true;
                    IsVisParamSettingView = false;
                    IsVisServiceFuncView = false;
                    IsVisUserMgtView = false;
                    //IsVisGlueDamMonView = true;
                    IsVisRealTimeAlarmView = true;
                    IsVisHistoricalAlarmView = false;
                    break;
            }
        }

        private void LogoutEvent(LoginMsgModel model)
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var loginRequired = config.AppSettings.Settings["loginreqd"]?.Value;

            if (int.TryParse(loginRequired, out int result) && result > 0)
            {
                IsVisElTracView = true;
                IsVisGlueDamView = true;
                IsVisParamSettingView = false;
                IsVisServiceFuncView = false;
                IsVisUserMgtView = false;
                //IsVisGlueDamMonView = true;
                IsVisRealTimeAlarmView = true;
                IsVisHistoricalAlarmView = false;
            }
            else
            {
                IsVisElTracView = true;
                IsVisGlueDamView = true;
                IsVisParamSettingView = true;
                IsVisServiceFuncView = true;
                IsVisUserMgtView = true;
                //IsVisGlueDamMonView = true;
                IsVisRealTimeAlarmView = true;
                IsVisHistoricalAlarmView = true;
            }
        }

        private void PopUpOn(PopUpModel model)
        {
            PopUp = true;
        }

        private void PopUpOff(PopUpModel model)
        {
            PopUp = false;
        }

        private void SetDrAutoOn()
        {
            this.plcService.WriteSetDrAutoOn();
        }

        private void SetDrAutoOff()
        {
            this.plcService.WriteSetDrAutoOff();
        }

        private void SetDrCtrgOn()
        {
            this.plcService.WriteSetDrCtrgOn();
        }

        private void SetDrCtrgOff()
        {
            this.plcService.WriteSetDrCtrgOff();
        }

        private void SetDrManOn()
        {
            this.plcService.WriteSetDrManOn();
        }

        private void SetDrManOff()
        {
            this.plcService.WriteSetDrManOff();
        }

        public void ElMode(object sender, RoutedEventArgs e)
        {
            this.plcService.WriteElCusMode(true);
        }

        public void CusMode(object sender, RoutedEventArgs e)
        {
            this.plcService.WriteElCusMode(false);
        }
    }
}
