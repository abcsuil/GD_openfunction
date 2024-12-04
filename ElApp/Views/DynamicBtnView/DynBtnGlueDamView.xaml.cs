using ElApp.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace ElApp.Views.DynamicBtnView
{
    /// <summary>
    /// DynBtnGlueDamView.xaml 的交互逻辑
    /// </summary>
    public partial class DynBtnGlueDamView : UserControl
    {
        public DynBtnGlueDamView()
        {
            InitializeComponent();
        }

        private async void OneClickCalibBtn_Click(object sender, RoutedEventArgs e)
        {
            OneClickCalibBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            OneClickCalibBtn.IsEnabled = true;
        }
    }
}
