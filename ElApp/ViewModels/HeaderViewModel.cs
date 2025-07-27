using ElApp.Core;
using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Services.MsgBox;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using ElApp.Shared.Extensions;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

namespace ElApp.ViewModels
{
    public class AlarmData : BindableBase
    {
        #region AlarmData Fields
        private bool plcCommInterrupted;
        private bool group0CommStatus;
        private bool group1CommStatus;
        private bool opSideSensorError;
        private bool drSideSensorError;
        private bool opSideExMechLimit;
        private bool drSideExMechLimit;
        private bool opSideInMechLimit;
        private bool drSideInMechLimit;
        private bool opSideMaxLimit;
        private bool opSideMinLimit;
        private bool drSideMaxLimit;
        private bool drSideMinLimit;
        private bool flutingBreak;
        private bool linerBreak;
        private bool alarmDummy1;
        private bool alarmDummy2;
        #endregion


        #region AlarmData Properties
        public bool PlcCommInterrupted
        {
            get { return plcCommInterrupted; }
            set { SetProperty(ref plcCommInterrupted, value); }
        }

        public bool Group0CommStatus
        {
            get { return group0CommStatus; }
            set { SetProperty(ref group0CommStatus, value); }
        }

        public bool Group1CommStatus
        {
            get { return group1CommStatus; }
            set { SetProperty(ref group1CommStatus, value); }
        }

        public bool OpSideSensorError
        {
            get { return opSideSensorError; }
            set { SetProperty(ref opSideSensorError, value); }
        }

        public bool DrSideSensorError
        {
            get { return drSideSensorError; }
            set { SetProperty(ref drSideSensorError, value); }
        }

        public bool OpSideExMechLimit
        {
            get { return opSideExMechLimit; }
            set { SetProperty(ref opSideExMechLimit, value); }
        }

        public bool DrSideExMechLimit
        {
            get { return drSideExMechLimit; }
            set { SetProperty(ref drSideExMechLimit, value); }
        }

        public bool OpSideInMechLimit
        {
            get { return opSideInMechLimit; }
            set { SetProperty(ref opSideInMechLimit, value); }
        }

        public bool DrSideInMechLimit
        {
            get { return drSideInMechLimit; }
            set { SetProperty(ref drSideInMechLimit, value); }
        }

        public bool OpSideMaxLimit
        {
            get { return opSideMaxLimit; }
            set { SetProperty(ref opSideMaxLimit, value); }
        }

        public bool OpSideMinLimit
        {
            get { return opSideMinLimit; }
            set { SetProperty(ref opSideMinLimit, value); }
        }

        public bool DrSideMaxLimit
        {
            get { return drSideMaxLimit; }
            set { SetProperty(ref drSideMaxLimit, value); }
        }

        public bool DrSideMinLimit
        {
            get { return drSideMinLimit; }
            set { SetProperty(ref drSideMinLimit, value); }
        }

        public bool FlutingBreak
        {
            get { return flutingBreak; }
            set { SetProperty(ref flutingBreak, value); }
        }

        public bool LinerBreak
        {
            get { return linerBreak; }
            set { SetProperty(ref linerBreak, value); }
        }

        public bool AlarmDummy1
        {
            get { return alarmDummy1; }
            set { SetProperty(ref alarmDummy1, value); }
        }

        public bool AlarmDummy2
        {
            get { return alarmDummy2; }
            set { SetProperty(ref alarmDummy2, value); }
        }
        #endregion
    }

    public class HeaderViewModel : NavigationViewModel
    {
        // Fields
        private string? currentDate;
        private string? currentTime;
        private DispatcherTimer timer;
        private ConnectionStates plcConnectionState;
        private int plcScanTime;
        private string? userInfo;
        private int plateFollowFluting;
        private int plateFollowLiner;
        private ushort customPopup;
        private string flutingTxt;
        private string linerTxt;
        private string errorTxt;
        private bool manAutoLed;
        private string manualTxt;
        private string automaticTxt;
        private bool isLoggedIn;

        private readonly IPlcService plcService;
        private readonly AlarmService alarmService;
        private readonly IDialogService dialogService;
        private readonly IEventAggregator eventAggregator;
        private readonly IMessageBox messageBox;
        private readonly LoginService loginService;

        Action<string, bool> action;
        private Dispatcher dispatcher = Application.Current.Dispatcher;

        public static AlarmData AlarmData { get; set; } = new AlarmData();
        public DelegateCommand LoginLogoutCommand { get; private set; }
        public DelegateCommand LanguageCommand { get; private set; }


        // Properties
        public string? CurrentDate
        {
            get { return currentDate; }
            set
            {
                currentDate = value;
                RaisePropertyChanged();
            }
        }

        public string? CurrentTime
        {
            get { return currentTime; }
            set
            {
                currentTime = value;
                RaisePropertyChanged();
            }
        }

        public ConnectionStates PlcConnectionState
        {
            get { return plcConnectionState; }
            set { SetProperty(ref plcConnectionState, value); }
        }

        public int PlcScanTime
        {
            get { return plcScanTime; }
            set { SetProperty(ref plcScanTime, value); }
        }

        public string? UserInfo
        {
            get { return userInfo; }
            set { SetProperty(ref userInfo, value); }
        }

        public int PlateFollowFluting
        {
            get { return plateFollowFluting; }
            set { SetProperty(ref plateFollowFluting, value); }
        }

        public int PlateFollowLiner
        {
            get { return plateFollowLiner; }
            set { SetProperty(ref plateFollowLiner, value); }
        }

        public ushort CustomPopup
        {
            get { return customPopup; }
            set { SetProperty(ref customPopup, value); }
        }

        public string FlutingTxt
        {
            get { return flutingTxt; }
            set { SetProperty(ref flutingTxt, value); }
        }

        public string LinerTxt
        {
            get { return linerTxt; }
            set { SetProperty(ref linerTxt, value); }
        }

        public string ErrorTxt
        {
            get { return errorTxt; }
            set { SetProperty(ref errorTxt, value); }
        }

        public bool ManAutoLed
        {
            get { return manAutoLed; }
            set { SetProperty(ref manAutoLed, value); }
        }

        public string ManualTxt
        {
            get { return manualTxt; }
            set { SetProperty(ref manualTxt, value); }
        }

        public string AutomaticTxt
        {
            get { return automaticTxt; }
            set { SetProperty(ref automaticTxt, value); }
        }

        public bool IsLoggedIn
        {
            get => isLoggedIn;
            set
            {
                if (SetProperty(ref isLoggedIn, value))
                {
                    RaisePropertyChanged(nameof(UserImage));
                }
            }
        }

        public string UserImage => IsLoggedIn
            ? @"\Assets\Header\Logout.png"
            : @"\Assets\Header\Login.png";


        // Ctor
        public HeaderViewModel(IPlcService plcservice, AlarmService alarmService, Action<string, bool> alarmTrig,
            IDialogService dialogService, IEventAggregator eventAggregator, IMessageBox messageBox, LoginService loginService)
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += TimeTick;
            timer.Start();

            this.plcService = plcservice;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            this.PropertyChanged += OnPropertyChanged;

            this.action = alarmTrig;
            this.alarmService = alarmService;
            this.alarmService.AlarmTriggerOn += AlmOnTrigger;
            this.alarmService.AlarmTriggerOff += AlmOffTrigger;

            this.dialogService = dialogService;
            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LoginEvent, arg => arg.Code == 300);
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LogoutEvent, arg => arg.Code == 301);
            this.eventAggregator.GetEvent<ChangeLangEvent>().Subscribe(SwitchToChinese, arg => arg.Code == 100);
            this.eventAggregator.GetEvent<ChangeLangEvent>().Subscribe(SwitchToEnglish, arg => arg.Code == 101);

            this.messageBox = messageBox;

            this.loginService = loginService;
            LoginLogoutCommand = new DelegateCommand(LoginLogout);
            LanguageCommand = new DelegateCommand(Language);

            if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
            {
                FlutingTxt = "瓦纸";
                LinerTxt = "里纸";
                ErrorTxt = "N.A.";
                ManualTxt = "手动";
                AutomaticTxt = "自动";
            }
            else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
            {
                FlutingTxt = "Fluting";
                LinerTxt = "Liner";
                ErrorTxt = "N.A.";
                ManualTxt = "Manual";
                AutomaticTxt = "Automatic";
            }
        }

        // Functions
        private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (nameof(CustomPopup) == e.PropertyName)
            {
                switch (CustomPopup)
                {
                    case 1:
                        this.messageBox.Info($"用户自定义弹窗1");
                        break;
                    case 2:
                        this.messageBox.Error($"用户自定义弹窗2");
                        break;
                    case 3:
                        this.messageBox.Fatal($"用户自定义弹窗3");
                        break;
                }
            }
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            PlcConnectionState = this.plcService.ConnectionState;
            PlcScanTime = (int)this.plcService.ScanTime.TotalMilliseconds;

            AlarmData.PlcCommInterrupted = (0 == plcConnectionState) ? true : false;
            AlarmData.Group0CommStatus = this.plcService.Group0CommStatus;
            AlarmData.Group1CommStatus = this.plcService.Group1CommStatus;
            AlarmData.OpSideSensorError = this.plcService.OpSideSensorError;
            AlarmData.DrSideSensorError = this.plcService.DrSideSensorError;
            AlarmData.OpSideExMechLimit = this.plcService.OpSideExMechLimit;
            AlarmData.DrSideExMechLimit = this.plcService.DrSideExMechLimit;
            AlarmData.OpSideInMechLimit = this.plcService.OpSideInMechLimit;
            AlarmData.DrSideInMechLimit = this.plcService.DrSideInMechLimit;
            AlarmData.OpSideMaxLimit = this.plcService.OpSideMaxLimit;
            AlarmData.OpSideMinLimit = this.plcService.OpSideMinLimit;
            AlarmData.DrSideMaxLimit = this.plcService.DrSideMaxLimit;
            AlarmData.DrSideMinLimit = this.plcService.DrSideMinLimit;
            AlarmData.FlutingBreak = this.plcService.FlutingBreak;
            AlarmData.LinerBreak = this.plcService.LinerBreak;

            PlateFollowFluting = Convert.ToInt32(this.plcService.PlateFollowFluting);
            PlateFollowLiner = Convert.ToInt32(this.plcService.PlateFollowLiner);

            CustomPopup = this.plcService.CustomPopup;
            ManAutoLed = this.plcService.ManAutoLed;
        }

        private void TimeTick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            CurrentDate = DateTime.Now.ToString("yyyy/MM/dd");
            CurrentTime = DateTime.Now.ToString("HH:mm:ss");
        }

        private void AlmOnTrigger(object? sender, AlarmTriggerOnEventArgs e)
        {
            dispatcher.BeginInvoke(action, e.Msg, true);
        }

        private void AlmOffTrigger(object? sender, EventArgs e)
        {
            dispatcher.BeginInvoke(action, "", false);
        }

        private void LoginLogout()
        {
            if (IsLoggedIn)
            {
                string logout = ElApp.Resources.ResourceExtension.Instance.LogoutQuestion;
                if (MessageBoxResult.Yes == messageBox.Show(logout, "", MessageBoxButton.YesNo, MessageBoxImage.Question))
                {
                    this.loginService.Logout();
                }
            }
            else
            {
                this.dialogService.ShowDialog("Login");
            }
        }

        private void Language()
        {
            this.dialogService.ShowDialog("Language");
        }

        private void LoginEvent(LoginMsgModel model)
        {
            UserInfo = model.Name + "-" + ((Role)model.Role).DescToText();
            IsLoggedIn = true;
        }

        private void LogoutEvent(LoginMsgModel model)
        {
            UserInfo = "";
            IsLoggedIn = false;
        }

        private void SwitchToChinese(ChangeLangModel model)
        {
            FlutingTxt = "瓦纸";
            LinerTxt = "里纸";
            ErrorTxt = "N.A.";
            ManualTxt = "手动";
            AutomaticTxt = "自动";
        }

        private void SwitchToEnglish(ChangeLangModel model)
        {
            FlutingTxt = "Fluting";
            LinerTxt = "Liner";
            ErrorTxt = "N.A.";
            ManualTxt = "Manual";
            AutomaticTxt = "Automatic";
        }
    }
}
