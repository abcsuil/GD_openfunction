using System.Windows;
using System.Windows.Controls.Primitives;

namespace ElApp.Shared.Controls.Buttons
{
    public class ElLedToggleButton : ToggleButton
    {
        // Fields
        public static readonly DependencyProperty LedProperty =
            DependencyProperty.Register("Led", typeof(bool), typeof(ElLedToggleButton), new PropertyMetadata(false));


        // Properties
        public bool Led
        {
            get { return (bool)GetValue(LedProperty); }
            set { SetValue(LedProperty, value); }
        }
    }
}
