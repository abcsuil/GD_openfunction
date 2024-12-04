using ElApp.Extensions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views
{
    /// <summary>
    /// BtnHostView.xaml 的交互逻辑
    /// </summary>
    public partial class BtnHostView : UserControl
    {
        public BtnHostView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                OpenElTracViewBtn,
                OpenGlueDamViewBtn,
                OpenParamSettingViewBtn,
                OpenServiceFuncViewBtn,
                OpenUserMgtViewBtn,
                OpenGlueDamMonViewBtn,
                OpenRealTimeAlarmViewBtn,
                OpenHistoricalAlarmViewBtn,
                SetFlutingDrManBtn,
                SetFlutingDrCtrgBtn,
                SetFlutingDrAutoBtn,
                ElCusModeBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private async void SetFlutingDrManBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            SetFlutingDrManBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrManBtn.IsEnabled = true;
        }

        private async void SetFlutingDrCtrgBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            SetFlutingDrCtrgBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrCtrgBtn.IsEnabled = true;
        }

        private async void SetFlutingDrAutoBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            SetFlutingDrAutoBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            SetFlutingDrAutoBtn.IsEnabled = true;
        }
    }
}
