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
            Button[] buttons = new Button[]
            {
                OpenElTracViewBtn,
                OpenGlueDamViewBtn,
                OpenParamSettingViewBtn,
                OpenServiceFuncViewBtn,
                OpenUserMgtViewBtn,
                OpenGlueDamMonViewBtn,
                OpenRealTimeAlarmViewBtn,
                OpenHistoricalAlarmViewBtn,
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
