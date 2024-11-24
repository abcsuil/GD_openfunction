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
        public ElTracView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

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

        private void Increase(object sender, RoutedEventArgs e)
        {
            //PART_Slider.Value++;
        }

        private void Decrease(object sender, RoutedEventArgs e)
        {
            //PART_Slider.Value--;
        }
    }
}
