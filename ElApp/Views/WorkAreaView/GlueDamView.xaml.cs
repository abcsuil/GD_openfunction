using ElApp.Extensions;
using ElApp.Shared.Events;
using Prism.Events;
using System;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// GlueDamView.xaml 的交互逻辑
    /// </summary>
    public partial class GlueDamView : UserControl
    {
        // Fields
        private IEventAggregator eventAggregator;


        // Ctor
        public GlueDamView(IEventAggregator eventAggregator)
        {
            InitializeComponent();

            InitializeMainSensorVis();
            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SensorValueVisOn, arg => arg.Code == 200);
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Subscribe(SensorValueVisOff, arg => arg.Code == 201);

            RemoveButtonStylus();
        }


        // Functions
        private void InitializeMainSensorVis()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string mainsensor = config.AppSettings.Settings["mainsensor"].Value;

            if ("1" == mainsensor)
            {
                CpDrSideSensorValue.Visibility = Visibility.Visible;
                CpOpSideSensorValue.Visibility = Visibility.Visible;
                DrImg.Visibility = Visibility.Collapsed;
                OpImg.Visibility = Visibility.Collapsed;
            }
            else
            {
                CpDrSideSensorValue.Visibility = Visibility.Collapsed;
                CpOpSideSensorValue.Visibility = Visibility.Collapsed;
                DrImg.Visibility = Visibility.Visible;
                OpImg.Visibility = Visibility.Visible;
            }
        }

        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                DrSidePlatePlusBtn,
                DrSidePlateMinusBtn,
                DrSideOffsetPlusOneBtn,
                DrSideOffsetMinusOneBtn,
                OpSidePlatePlusBtn,
                OpSidePlateMinusBtn,
                OpSideOffsetPlusOneBtn,
                OpSideOffsetMinusOneBtn
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private void TextBox_OnGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            tb.Clear();

            BindingExpression expression = tb.GetBindingExpression(TextBox.TextProperty);
            if (expression == null) return;
            // disable updates from source
            BindingOperations.ClearBinding(tb, TextBlock.TextProperty);
            tb.SetBinding(TextBox.TextProperty, new Binding(expression.ParentBinding.Path.Path)
            {
                Mode = BindingMode.OneWayToSource,
                UpdateSourceTrigger = UpdateSourceTrigger.Explicit,
                FallbackValue = tb.Text,
                Converter = new Converters.InputNullFloatConverter(),
                ConverterParameter = 0,
            });
        }

        private void TextBox_OnLostFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            BindingExpression expression = tb.GetBindingExpression(TextBox.TextProperty);
            if (expression == null) return;
            // send current value to source
            //expression.UpdateSource();
            // enable updates from source
            BindingOperations.ClearBinding(tb, TextBlock.TextProperty);
            tb.SetBinding(TextBox.TextProperty, new Binding(expression.ParentBinding.Path.Path)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
                Converter = new Converters.InputNullFloatConverter(),
                ConverterParameter = 0,
            });
        }

        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox? tb = sender as TextBox;
                if (tb == null) return;
                BindingExpression expression = tb.GetBindingExpression(TextBox.TextProperty);
                if (expression == null) return;
                // send current value to source
                //expression.UpdateSource();
                // enable updates from source
                BindingOperations.ClearBinding(tb, TextBlock.TextProperty);
                tb.SetBinding(TextBox.TextProperty, new Binding(expression.ParentBinding.Path.Path)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
                    Converter = new Converters.InputNullFloatConverter(),
                    ConverterParameter = 0,
                });

                Keyboard.ClearFocus();
                Keyboard.Focus((IInputElement)tb.Parent);
            }
        }

        private void SensorValueVisOn(ToggleMsgModel model)
        {
            CpDrSideSensorValue.Visibility = Visibility.Visible;
            CpOpSideSensorValue.Visibility = Visibility.Visible;
            DrImg.Visibility = Visibility.Collapsed;
            OpImg.Visibility = Visibility.Collapsed;
        }

        private void SensorValueVisOff(ToggleMsgModel model)
        {
            CpDrSideSensorValue.Visibility = Visibility.Collapsed;
            CpOpSideSensorValue.Visibility = Visibility.Collapsed;
            DrImg.Visibility = Visibility.Visible;
            OpImg.Visibility = Visibility.Visible;
        }

        private async void DrSidePlatePlusBtn_Click(object sender, RoutedEventArgs e)
        {
            DrSidePlatePlusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            DrSidePlatePlusBtn.IsEnabled = true;
        }

        private async void DrSidePlateMinusBtn_Click(object sender, RoutedEventArgs e)
        {
            DrSidePlateMinusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            DrSidePlateMinusBtn.IsEnabled = true;
        }

        private async void OpSidePlateMinusBtn_Click(object sender, RoutedEventArgs e)
        {
            OpSidePlateMinusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            OpSidePlateMinusBtn.IsEnabled = true;
        }

        private async void OpSidePlatePlusBtn_Click(object sender, RoutedEventArgs e)
        {
            OpSidePlatePlusBtn.IsEnabled = false;
            DispatcherHelper.DoEvents();
            await Task.Delay(500);
            OpSidePlatePlusBtn.IsEnabled = true;
        }
    }
}
