using ElApp.Extensions;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// GlueDamSimView.xaml 的交互逻辑
    /// </summary>
    public partial class GlueDamSimView : UserControl
    {
        public GlueDamSimView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                DrSideSimPlusBtn,
                DrSideSimMinusBtn,
                OpSideSimPlusBtn,
                OpSideSimMinusBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private async void DrSideSimPlusBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            DrSideSimPlusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            DrSideSimPlusBtn.IsEnabled = true;
        }

        private async void DrSideSimMinusBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            DrSideSimMinusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            DrSideSimMinusBtn.IsEnabled = true;
        }

        private async void OpSideSimMinusBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            OpSideSimMinusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            OpSideSimMinusBtn.IsEnabled = true;
        }

        private async void OpSideSimPlusBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            OpSideSimPlusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            OpSideSimPlusBtn.IsEnabled = true;
        }
    }
}
