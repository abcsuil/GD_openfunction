using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Services.MsgBox;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using ElApp.ViewModels;
using Prism.Dialogs;
using Prism.Events;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace ElApp.Views
{
    /// <summary>
    /// HeaderView.xaml 的交互逻辑
    /// </summary>
    public partial class HeaderView : UserControl
    {
        // Fields
        private IEventAggregator eventAggregator;

        public static readonly DependencyProperty InfoProductionProperty =
           DependencyProperty.Register("InfoProduction", typeof(string), typeof(HeaderView), new PropertyMetadata("Production"));


        // Properties
        public string InfoProduction
        {
            get { return (string)GetValue(InfoProductionProperty); }
            set { SetValue(InfoProductionProperty, value); }
        }


        // Ctor
        public HeaderView(IPlcService plcService, AlarmService alarmService, IDialogService dialogService, IEventAggregator eventAggregator, IMessageBox messageBox, LoginService loginService)
        {
            InitializeComponent();

            HeaderViewModel headerViewModel = new HeaderViewModel(plcService, alarmService, AlarmTrigger, dialogService, eventAggregator, messageBox, loginService);
            this.DataContext = headerViewModel;

            InitializeHeaderSpeedVis();
            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SpeedVisOn, arg => arg.Code == 100);
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SpeedVisOff, arg => arg.Code == 101);

            Binding binding = new Binding();
            binding.Source = ElApp.Resources.ResourceExtension.Instance;
            binding.Path = new PropertyPath("Info_Production");
            BindingOperations.SetBinding(this, InfoProductionProperty, binding);

            RemoveButtonStylus();
        }


        // Functions
        private void InitializeHeaderSpeedVis()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string hdrspd = config.AppSettings.Settings["hdrspd"].Value;

            if ("1" == hdrspd)
            {
                txbSpeedTxt.Visibility = Visibility.Visible;
                txbSpeedValue.Visibility = Visibility.Visible;
            }
            else
            {
                txbSpeedTxt.Visibility = Visibility.Collapsed;
                txbSpeedValue.Visibility = Visibility.Collapsed;
            }
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                LoginBtn,
                LanguageBtn,
                PopupBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private void AlarmTrigger(string arg1, bool arg2)
        {
            if (!arg2)
            {
                alarmBar.Display("Other", InfoProduction, true);
            }
            else
            {
                alarmBar.Display("Error", arg1, arg2);
            }
        }

        //private void OnAlarm(object sender, RoutedEventArgs e)
        //{
        //    string alarmType = radioError.IsChecked.Value ? "Error"
        //        : radioWarning.IsChecked.Value ? "Warning"
        //        : "Other";

        //    alarmBar.Display(alarmType, txtMessage.Text, alarmCb.IsChecked);
        //}
        private void SpeedVisOn(ToggleMsgModel model)
        {
            txbSpeedTxt.Visibility = Visibility.Visible;
            txbSpeedValue.Visibility = Visibility.Visible;
        }

        private void SpeedVisOff(ToggleMsgModel model)
        {
            txbSpeedTxt.Visibility = Visibility.Collapsed;
            txbSpeedValue.Visibility = Visibility.Collapsed;
        }

        private void PopUpOn(object sender, RoutedEventArgs e)
        {
            PopUpModel message = new PopUpModel()
            {
                Code = 100,
            };
            this.eventAggregator.GetEvent<PopUpEvent>().Publish(message);
        }

        private void PopUpOff(object sender, RoutedEventArgs e)
        {
            PopUpModel message = new PopUpModel()
            {
                Code = 101,
            };
            this.eventAggregator.GetEvent<PopUpEvent>().Publish(message);
        }
    }
}
