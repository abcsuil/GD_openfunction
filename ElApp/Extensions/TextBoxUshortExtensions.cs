using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ElApp.Extensions
{
    public static class TextBoxUshortExtensions
    {
        #region UshortRange

        public static readonly DependencyProperty UshortRangeProperty = DependencyProperty.RegisterAttached("UshortRange", typeof(bool), typeof(TextBoxUshortExtensions), new PropertyMetadata(false, OnUshortRangeChanged));

        public static bool GetUshortRange(DependencyObject obj)
        {
            return (bool)obj.GetValue(UshortRangeProperty);
        }

        public static void SetUshortRange(DependencyObject obj, bool value)
        {
            obj.SetValue(UshortRangeProperty, value);
        }

        #endregion

        #region UshortMinimum

        public static readonly DependencyProperty UshortMinimumProperty = DependencyProperty.RegisterAttached("UshortMinimum", typeof(ushort), typeof(TextBoxUshortExtensions), new PropertyMetadata(ushort.MinValue));

        public static ushort GetUshortMinimum(DependencyObject obj)
        {
            return (ushort)obj.GetValue(UshortMinimumProperty);
        }

        public static void SetUshortMinimum(DependencyObject obj, ushort value)
        {
            obj.SetValue(UshortMinimumProperty, value);
        }

        #endregion

        #region UshortMaximum

        public static readonly DependencyProperty UshortMaximumProperty = DependencyProperty.RegisterAttached("UshortMaximum", typeof(ushort), typeof(TextBoxUshortExtensions), new PropertyMetadata(ushort.MaxValue));

        public static ushort GetUshortMaximum(DependencyObject obj)
        {
            return (ushort)obj.GetValue(UshortMaximumProperty);
        }

        public static void SetUshortMaximum(DependencyObject obj, ushort value)
        {
            obj.SetValue(UshortMaximumProperty, value);
        }

        #endregion

        private static void OnUshortRangeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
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
            ushort value;
            ushort minimum = GetUshortMinimum(tb);
            ushort maximum = GetUshortMaximum(tb);
            if ((!ushort.TryParse(fullText, out value) && "-" != fullText) || value < minimum || value > maximum)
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
            ushort value;
            ushort minimum = GetUshortMinimum(tb);
            ushort maximum = GetUshortMaximum(tb);
            if (!ushort.TryParse(fullText, out value) || value < minimum || value > maximum)
            {
                e.CancelCommand();
            }
        }


    }
}
