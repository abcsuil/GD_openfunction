using System.Windows;
using System.Windows.Markup;

namespace ElApp.Extensions
{
    sealed class CultureBehavior
    {
        // Fields
        public static readonly DependencyProperty CultureProperty =
            DependencyProperty.RegisterAttached("Culture", typeof(string), typeof(CultureBehavior), new PropertyMetadata(OnCultureChanged));


        // Properties
        public static string GetCulture(DependencyObject obj)
        {
            return (string)obj.GetValue(CultureProperty);
        }

        public static void SetCulture(DependencyObject obj, string value)
        {
            obj.SetValue(CultureProperty, value);
        }


        //Functions
        private static void OnCultureChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            var element = obj as FrameworkElement;
            if (null == element) { return; }

            element.Language = XmlLanguage.GetLanguage(e.NewValue.ToString());
        }
    }
}
