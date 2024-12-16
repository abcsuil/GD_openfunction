using ElApp.Extensions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// ParamSetting2View.xaml 的交互逻辑
    /// </summary>
    public partial class ParamSetting2View : UserControl
    {
        public ParamSetting2View()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                CommResetBtn,
                OpenParamSettingViewBtn,
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private async void CommResetBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            CommResetBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            CommResetBtn.IsEnabled = true;
        }
    }
}
