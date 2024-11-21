using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// AlarmHistView.xaml 的交互逻辑
    /// </summary>
    public partial class HistoricalAlarmView : UserControl
    {
        public HistoricalAlarmView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                SearchBtn,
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
