using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views
{
    /// <summary>
    /// LanguageView.xaml 的交互逻辑
    /// </summary>
    public partial class LanguageView : UserControl
    {
        public LanguageView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                ChineseBtn,
                EnglishBtn,
                QuitHmiBtn,
                ConfirmBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }
    }
}
