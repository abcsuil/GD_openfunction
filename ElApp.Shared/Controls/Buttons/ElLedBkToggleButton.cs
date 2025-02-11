using System.Windows;
using System.Windows.Controls.Primitives;

namespace ElApp.Shared.Controls.Buttons
{
    public class ElLedBkToggleButton : ToggleButton
    {
        // Fields
        public static readonly DependencyProperty LedProperty =
            DependencyProperty.Register("Led", typeof(bool), typeof(ElLedBkToggleButton), new PropertyMetadata(false));

        public static readonly DependencyProperty LockToggleProperty =
            DependencyProperty.Register("LockToggle", typeof(bool), typeof(ElLedBkToggleButton), new UIPropertyMetadata(false));


        // Properties
        public bool Led
        {
            get { return (bool)GetValue(LedProperty); }
            set { SetValue(LedProperty, value); }
        }

        public bool LockToggle
        {
            get { return (bool)GetValue(LockToggleProperty); }
            set { SetValue(LockToggleProperty, value); }
        }


        // Fields
        protected override void OnToggle()
        {
            if (!LockToggle)
            {
                base.OnToggle();
            }
        }
    }
}
