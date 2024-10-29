using ElApp.Core;
using ElApp.Extensions.UserMgt;
using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using ElApp.Shared.Extensions;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Windows;
using System.Windows.Media.Converters;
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

        private readonly IPlcService plcService;
        private readonly AlarmService alarmService;
        private readonly IDialogService dialogService;
        private readonly IEventAggregator eventAggregator;

        Action<string, bool> action;
        private Dispatcher dispatcher = Application.Current.Dispatcher;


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

        public static AlarmData AlarmData { get; set; } = new AlarmData();

        public DelegateCommand LoginCommand { get; private set; }


        // Ctor
        public HeaderViewModel(IPlcService plcservice, AlarmService alarmService, Action<string, bool> alarmTrig,
            IDialogService dialogService, IEventAggregator eventAggregator)
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += TimeTick;
            timer.Start();

            this.plcService = plcservice;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);

            this.action = alarmTrig;
            this.alarmService = alarmService;
            this.alarmService.AlarmTriggerOn += AlmOnTrigger;
            this.alarmService.AlarmTriggerOff += AlmOffTrigger;

            this.dialogService = dialogService;
            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LoginEvent, arg => arg.Code == 300);

            LoginCommand = new DelegateCommand(Login);
        }


        // Functions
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

        private void Login()
        {
            this.dialogService.ShowDialog("Login", callback =>
            {
                if (ButtonResult.OK == callback.Result) { }
                else { }
            });
        }

        private void LoginEvent(LoginMsgModel model)
        {
            UserInfo = model.Name + "-" + ((Role)model.Role).ToChineseText();
        }
    }
}
