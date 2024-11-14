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
    /// SensorSettingView.xaml 的交互逻辑
    /// </summary>
    public partial class SensorSettingView : UserControl
    {
        public SensorSettingView()
        {
            InitializeComponent();
        }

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
    }
}
