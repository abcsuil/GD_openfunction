using ElApp.Shared.Events;
using Prism.Events;
using System;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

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

            RemoveButtonStylus();
        }


        // Functions
        private void RemoveButtonStylus()
        {
            ButtonBase[] buttons = new ButtonBase[]
            {
                OpenParamSetting2View,
            };
            foreach (var item in buttons)
            {
                Stylus.SetIsFlicksEnabled(item, false);
                Stylus.SetIsPressAndHoldEnabled(item, false);
                Stylus.SetIsTapFeedbackEnabled(item, false);
                Stylus.SetIsTouchFeedbackEnabled(item, false);
            }
        }

        private void SpeedVisOn(object sender, RoutedEventArgs e)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["hdrspd"])
            {
                config.AppSettings.Settings.Add("hdrspd", "1");
            }
            else
            {
                config.AppSettings.Settings["hdrspd"].Value = "1";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 100,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }

        private void SpeedVisOff(object sender, RoutedEventArgs e)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["hdrspd"])
            {
                config.AppSettings.Settings.Add("hdrspd", "0");
            }
            else
            {
                config.AppSettings.Settings["hdrspd"].Value = "0";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 101,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }

        private void SensorValueVisOn(object sender, RoutedEventArgs e)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["mainsensor"])
            {
                config.AppSettings.Settings.Add("mainsensor", "1");
            }
            else
            {
                config.AppSettings.Settings["mainsensor"].Value = "1";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 200,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }

        private void SensorValueVisOff(object sender, RoutedEventArgs e)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["mainsensor"])
            {
                config.AppSettings.Settings.Add("mainsensor", "0");
            }
            else
            {
                config.AppSettings.Settings["mainsensor"].Value = "0";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ToggleMsgModel message = new ToggleMsgModel()
            {
                Code = 201,
            };
            this.eventAggregator.GetEvent<ToggleMsgEvent>().Publish(message);
        }

        #region TextBox Float
        private void TextBox_Float_OnGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            tb.Clear();
        }

        private void TextBox_Float_OnLostFocus(object sender, RoutedEventArgs e)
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
                ConverterParameter = 1,
            });

            //Keyboard.ClearFocus();
            //Keyboard.Focus((IInputElement)tb.Parent);
        }

        private void TextBox_Float_KeyUp(object sender, KeyEventArgs e)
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
                    ConverterParameter = 1,
                });

                Keyboard.ClearFocus();
                Keyboard.Focus((IInputElement)tb.Parent);
            }
        }
        #endregion

        #region TextBox Float Second
        private void TextBox_Float_Sec_OnGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            tb.Clear();
        }

        private void TextBox_Float_Sec_OnLostFocus(object sender, RoutedEventArgs e)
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
                Converter = new Converters.InputNullFloatSecConverter(),
                ConverterParameter = 1,
            });

            //Keyboard.ClearFocus();
            //Keyboard.Focus((IInputElement)tb.Parent);
        }

        private void TextBox_Float_Sec_KeyUp(object sender, KeyEventArgs e)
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
                    Converter = new Converters.InputNullFloatSecConverter(),
                    ConverterParameter = 1,
                });

                Keyboard.ClearFocus();
                Keyboard.Focus((IInputElement)tb.Parent);
            }
        }
        #endregion

        #region TextBox Ushort
        private void TextBox_Ushort_OnGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            tb.Clear();
        }

        private void TextBox_Ushort_OnLostFocus(object sender, RoutedEventArgs e)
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
                Converter = new Converters.InputNullUshortConverter(),
            });

            //Keyboard.ClearFocus();
            //Keyboard.Focus((IInputElement)tb.Parent);
        }

        private void TextBox_UShort_KeyUp(object sender, KeyEventArgs e)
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
                    Converter = new Converters.InputNullUshortConverter(),
                });

                Keyboard.ClearFocus();
                Keyboard.Focus((IInputElement)tb.Parent);
            }
        }
        #endregion

        #region TextBox Ushort Second
        private void TextBox_Ushort_Sec_OnGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox? tb = sender as TextBox;
            if (tb == null) return;
            tb.Clear();
        }

        private void TextBox_Ushort_Sec_OnLostFocus(object sender, RoutedEventArgs e)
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
                Converter = new Converters.InputNullUshortConverter(),
                ConverterParameter = 's',
            });

            //Keyboard.ClearFocus();
            //Keyboard.Focus((IInputElement)tb.Parent);
        }

        private void TextBox_UShort_Sec_KeyUp(object sender, KeyEventArgs e)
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
                    Converter = new Converters.InputNullUshortConverter(),
                    //ConverterParameter = 's',
                });

                Keyboard.ClearFocus();
                Keyboard.Focus((IInputElement)tb.Parent);
            }
        }
        #endregion
    }
}
