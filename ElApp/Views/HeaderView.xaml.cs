using ElApp.PlcService;
using ElApp.Services.Alarm;
using ElApp.Shared.Events;
using ElApp.ViewModels;
using Prism.Dialogs;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ElApp.Views
{
    /// <summary>
    /// HeaderView.xaml 的交互逻辑
    /// </summary>
    public partial class HeaderView : UserControl
    {
        // Ctor
        public HeaderView(IPlcService plcService, AlarmService alarmService, IDialogService dialogService, IEventAggregator eventAggregator)
        {
            InitializeComponent();

            HeaderViewModel headerViewModel = new HeaderViewModel(plcService, alarmService, AlarmTrigger, dialogService, eventAggregator);
            this.DataContext = headerViewModel;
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
    }
}
