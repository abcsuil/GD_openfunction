using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Services.MsgBox;
using ElApp.Shared.Events;
using ElApp.ViewModels;
using Prism.Dialogs;
using Prism.Events;
using System.Windows;
using System.Windows.Controls;

namespace ElApp.Views
{
    /// <summary>
    /// HeaderView.xaml 的交互逻辑
    /// </summary>
    public partial class HeaderView : UserControl
    {
        // Fields
        private IEventAggregator eventAggregator;


        // Ctor
        public HeaderView(IPlcService plcService, AlarmService alarmService, IDialogService dialogService, IEventAggregator eventAggregator, IMessageBox messageBox)
        {
            InitializeComponent();

            HeaderViewModel headerViewModel = new HeaderViewModel(plcService, alarmService, AlarmTrigger, dialogService, eventAggregator, messageBox);
            this.DataContext = headerViewModel;

            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SpeedVisOn, arg => arg.Code == 100);
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SpeedVisOff, arg => arg.Code == 101);
        }


        // Functions
        private void AlarmTrigger(string arg1, bool arg2)
        {
            if (!arg2)
            {
                alarmBar.Display("Other", "生 产 状 态", true);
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
        private void SpeedVisOff(ToggleMsgModel model)
        {
            txbSpeedTxt.Visibility = Visibility.Visible;
            txbSpeedValue.Visibility = Visibility.Visible;
        }

        private void SpeedVisOn(ToggleMsgModel model)
        {
            txbSpeedTxt.Visibility = Visibility.Collapsed;
            txbSpeedValue.Visibility = Visibility.Collapsed;
        }
    }
}
