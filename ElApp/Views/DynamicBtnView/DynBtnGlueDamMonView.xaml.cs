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

namespace ElApp.Views.DynamicBtnView
{
    /// <summary>
    /// DynBtnGlueDamMonView.xaml 的交互逻辑
    /// </summary>
    public partial class DynBtnGlueDamMonView : UserControl
    {
        // Fields
        private readonly IEventAggregator eventAggregator;


        // Ctor
        public DynBtnGlueDamMonView(IEventAggregator eventAggregator)
        {
            InitializeComponent();
            OpenGlueDamMonView2Btn.IsEnabled = false;
            OpenGlueDamMonRecViewBtn.IsEnabled = false;

            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<RecEnableMsgEvent>().Subscribe(BtnEnable, arg => arg.Code == 100);
        }


        // Functions
        private void BtnEnable(RecEnableMsgModel model)
        {
            OpenGlueDamMonView2Btn.IsEnabled = true;
            OpenGlueDamMonRecViewBtn.IsEnabled = true;
        }
    }
}
