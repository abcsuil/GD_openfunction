using ElApp.Shared.Events;
using Prism.Events;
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

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// ParamSettingView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamSettingView : UserControl
    {
        // Fields
        private IEventAggregator eventAggregator;


        // Ctor
        public ParamSettingView(IEventAggregator eventAggregator)
        {
            InitializeComponent();

            this.eventAggregator = eventAggregator;
        }

        private void SpeedVisOff(object sender, RoutedEventArgs e)
        {
            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 100,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }

        private void SpeedVisOn(object sender, RoutedEventArgs e)
        {
            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 101,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }
    }
}
