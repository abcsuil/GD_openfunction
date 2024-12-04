using ElApp.Extensions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views
{
    /// <summary>
    /// StaticBtnView.xaml 的交互逻辑
    /// </summary>
    public partial class StaticBtnView : UserControl
    {
        public StaticBtnView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                ResetBtn,
                PlateFollowFlutingBtn,
                PlateFollowLinerBtn,
                AutoManBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private async void ResetBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            ResetBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            ResetBtn.IsEnabled = true;
        }
    }
}
