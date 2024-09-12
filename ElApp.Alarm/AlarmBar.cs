using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace ElApp.Alarm
{
    public enum Appearance { Plain, Glass, Etched };
    public enum Animation { None, GlowPlus, Blip, GradientBlip }

    [ContentProperty("Items")]
    public class AlarmBar : ContentControl
    {
        private readonly List<Alarm> items = new List<Alarm>();

        private Appearance appearance;
        private Animation animation;
        private Control animationContainer;

        public static readonly DependencyProperty ActiveAlarmProperty =
            DependencyProperty.Register("ActiveAlarm", typeof(Alarm), typeof(AlarmBar));

        public static readonly DependencyProperty OuterBorderBrushProperty =
            DependencyProperty.Register("OuterBorderBrush", typeof(Brush), typeof(AlarmBar));

        public static readonly DependencyProperty CornerRadiusProperty =
            Border.CornerRadiusProperty.AddOwner(typeof(AlarmBar), new PropertyMetadata(new CornerRadius(4)));

        public static readonly DependencyProperty OuterBoarderThicknessProperty =
            DependencyProperty.Register("OuterBoarderThickness", typeof(Thickness), typeof(AlarmBar));

        public static readonly DependencyProperty StaticHighLightTemplateProperty =
            DependencyProperty.Register("StaticHighLightTemplate", typeof(ControlTemplate), typeof(AlarmBar));

        public static readonly DependencyProperty AnimatedHighLightStyleProperty =
            DependencyProperty.Register("AnimatedHighLightStyle", typeof(Style), typeof(AlarmBar));

        #region Interface...

        public List<Alarm> Items => items;

        public Alarm ActiveAlarm
        {
            get { return (Alarm)GetValue(ActiveAlarmProperty); }
            set { SetValue(ActiveAlarmProperty, value); }
        }

        public Brush OuterBorderBrush
        {
            get { return (Brush)GetValue(OuterBorderBrushProperty); }
            set { SetValue(OuterBorderBrushProperty, value); }
        }

        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public Thickness OuterBoarderThickness
        {
            get { return (Thickness)GetValue(OuterBoarderThicknessProperty); }
            set { SetValue(OuterBoarderThicknessProperty, value); }
        }

        internal ControlTemplate StaticHighLightTemplate
        {
            get { return (ControlTemplate)GetValue(StaticHighLightTemplateProperty); }
            set { SetValue(StaticHighLightTemplateProperty, value); }
        }

        internal Style AnimatedHighLightStyle
        {
            get { return (Style)GetValue(AnimatedHighLightStyleProperty); }
            set { SetValue(AnimatedHighLightStyleProperty, value); }
        }

        #endregion (interface)

        static AlarmBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AlarmBar), new FrameworkPropertyMetadata(typeof(AlarmBar)));
        }





    }
}
