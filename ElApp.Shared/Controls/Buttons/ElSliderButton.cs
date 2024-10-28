using System.Windows.Controls.Primitives;
using System.Windows;

namespace ElApp.Shared.Controls.Buttons
{
    public class ElSliderButton : ToggleButton
    {
        // Fields
        public static readonly DependencyProperty ButtonWidthProperty =
            DependencyProperty.Register("ButtonWidth", typeof(double), typeof(ElSliderButton), new PropertyMetadata(0.0));
        public static readonly DependencyProperty OnLabelProperty =
            DependencyProperty.Register("OnLabel", typeof(string), typeof(ElSliderButton), new PropertyMetadata(""));
        public static readonly DependencyProperty OffLabelProperty =
            DependencyProperty.Register("OffLabel", typeof(string), typeof(ElSliderButton), new PropertyMetadata(""));


        // Properties
        public double ButtonWidth
        {
            get { return (double)GetValue(ButtonWidthProperty); }
            set { SetValue(ButtonWidthProperty, value); }
        }

        public string OnLabel
        {
            get { return (string)GetValue(OnLabelProperty); }
            set { SetValue(OnLabelProperty, value); }
        }

        public string OffLabel
        {
            get { return (string)GetValue(OffLabelProperty); }
            set { SetValue(OffLabelProperty, value); }
        }
    }
}
