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
        // Ctor
        public GlueDamView()
        {
            InitializeComponent();

            RemoveButtonStylus();
        }


        // Functions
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
    }
}
