using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ElApp.Extensions
{
    public static class TextBoxFloatExtensions
    {
        #region FloatRange

        public static readonly DependencyProperty FloatRangeProperty =
            DependencyProperty.RegisterAttached("FloatRange", typeof(bool), typeof(TextBoxFloatExtensions), new PropertyMetadata(false, OnFloatRangeChanged));

        public static bool GetFloatRange(DependencyObject obj)
        {
            return (bool)obj.GetValue(FloatRangeProperty);
        }

        public static void SetFloatRange(DependencyObject obj, bool value)
        {
            obj.SetValue(FloatRangeProperty, value);
        }

        #endregion

        #region FloatMinimum

        public static readonly DependencyProperty FloatMinimumProperty = DependencyProperty.RegisterAttached("FloatMinimum", typeof(float), typeof(TextBoxFloatExtensions), new PropertyMetadata(float.MinValue));

        public static float GetFloatMinimum(DependencyObject obj)
        {
            return (float)obj.GetValue(FloatMinimumProperty);
        }

        public static void SetFloatMinimum(DependencyObject obj, float value)
        {
            obj.SetValue(FloatMinimumProperty, value);
        }

        #endregion

        #region FloatMaximum

        public static readonly DependencyProperty FloatMaximumProperty =
            DependencyProperty.RegisterAttached("FloatMaximum", typeof(float), typeof(TextBoxFloatExtensions), new PropertyMetadata(float.MaxValue));

        public static float GetFloatMaximum(DependencyObject obj)
        {
            return (float)obj.GetValue(FloatMaximumProperty);
        }

        public static void SetFloatMaximum(DependencyObject obj, float value)
        {
            obj.SetValue(FloatMaximumProperty, value);
        }

        #endregion

        private static void OnFloatRangeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (null != tb)
            {
                if ((bool)e.NewValue)
                {
                    tb.PreviewTextInput += TextBox_PreviewTextInput;
                    DataObject.AddPastingHandler(tb, TextBox_Pasting);
                }
                else
                {
                    tb.PreviewTextInput -= TextBox_PreviewTextInput;
                    DataObject.RemovePastingHandler(tb, TextBox_Pasting);
                }
            }
        }

        private static void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;
            string fullText = tb.SelectionLength > 0
                ? tb.Text.Remove(tb.SelectionStart, tb.SelectionLength).Insert(tb.SelectionStart, e.Text)
                : tb.Text.Insert(tb.SelectionStart, e.Text);
            float value;
            float minimum = GetFloatMinimum(tb);
            float maximum = GetFloatMaximum(tb);
            if ((!float.TryParse(fullText, out value) && "-" != fullText) || value < minimum || value > maximum)
            {
                e.Handled = true;
            }
        }

        private static void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            TextBox tb = sender as TextBox;
            string pasteText = e.DataObject.GetData(typeof(string)) as string;
            string fullText = tb.SelectionLength > 0
                ? tb.Text.Remove(tb.SelectionStart, tb.SelectionLength).Insert(tb.SelectionStart, pasteText)
                : tb.Text.Insert(tb.SelectionStart, pasteText);
            float value;
            float minimum = GetFloatMinimum(tb);
            float maximum = GetFloatMaximum(tb);
            if (!float.TryParse(fullText, out value) || value < minimum || value > maximum)
            {
                e.CancelCommand();
            }
        }
    }
}
