using ElApp.Extensions;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// ElTracView.xaml 的交互逻辑
    /// </summary>
    public partial class ElTracView : UserControl
    {
        // Ctor
        public ElTracView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }


        // Functions
        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                SetFlutingDrManBtn,
                SetFlutingDrCtrg,
                SetFlutingDrAutoBtn,
                ElTracUpBtn,
                ElTracDownBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        //DateTime lastClickTime = DateTime.Now;
        //object obj = new object();
        //int i = 0;

        private async void UpBtn_Click(object sender, RoutedEventArgs e)
        {
            ElTracUpBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            //var t = (DateTime.Now - lastClickTime).TotalMilliseconds;
            //i++;
            //lastClickTime = DateTime.Now;
            //System.Diagnostics.Debug.Print(t + "," + i + ";" + DateTime.Now);
            await Task.Delay(500);
            ElTracUpBtn.IsEnabled = true;
        }

        private async void DownBtn_Click(object sender, RoutedEventArgs e)
        {
            ElTracDownBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            ElTracDownBtn.IsEnabled = true;
        }

        private async void SetFlutingDrManBtn_Click(object sender, RoutedEventArgs e)
        {
            SetFlutingDrManBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrManBtn.IsEnabled = true;
        }

        private async void SetFlutingDrCtrg_Click(object sender, RoutedEventArgs e)
        {
            SetFlutingDrCtrg.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrCtrg.IsEnabled = true;
        }

        private async void SetFlutingDrAutoBtn_Click(object sender, RoutedEventArgs e)
        {
            SetFlutingDrAutoBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrAutoBtn.IsEnabled = true;
        }
    }
}
