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
        public HeaderView()
        {
            InitializeComponent();
        }

        private void OnAlarm(object sender, RoutedEventArgs e)
        {
            //string alarmId = radioError.IsChecked.Value ? "Error"
            //    : radioWarning.IsChecked.Value ? "Warning"
            //    : "Other";

            //alarmBar.Display(alarmId, txtMessage.Text, alarmCb.IsChecked);
        }
    }
}
