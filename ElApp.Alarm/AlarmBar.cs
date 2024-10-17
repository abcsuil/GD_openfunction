using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media;
using System.Windows;

namespace ElApp.AlarmBar
{
    public enum Appearance { Plain, Glass, Etched };
    public enum Animation { None, GlowPulse, Blip, GradientBlip };

    [ContentProperty("Items")]
    public class AlarmBar : ContentControl
    {
        private List<Alarm> _items = new List<Alarm>();

        private Appearance _appearance = Appearance.Plain;
        private Animation _animation = Animation.None;
        private Control _animationContainer;

        public static readonly DependencyProperty ActiveAlarmProperty =
            DependencyProperty.Register("ActiveAlarm", typeof(Alarm), typeof(AlarmBar));

        public static readonly DependencyProperty CornerRadiusProperty =
            Border.CornerRadiusProperty.AddOwner(typeof(AlarmBar), new PropertyMetadata(new CornerRadius(4)));

        public static readonly DependencyProperty OuterBorderBrushProperty =
            DependencyProperty.Register("OuterBorderBrush", typeof(Brush), typeof(AlarmBar));

        public static readonly DependencyProperty OuterBorderThicknessProperty =
            DependencyProperty.Register("OuterBorderThickness", typeof(Thickness), typeof(AlarmBar));

        public static readonly DependencyProperty StaticHighlightTemplateProperty =
            DependencyProperty.Register("StaticHighlightTemplate", typeof(ControlTemplate), typeof(AlarmBar));

        public static readonly DependencyProperty AnimatedHighlightStyleProperty =
            DependencyProperty.Register("AnimatedHighlightStyle", typeof(Style), typeof(AlarmBar));

        public List<Alarm> Items
        {
            get { return _items; }
        }

        public Alarm ActiveAlarm
        {
            get { return (Alarm)GetValue(ActiveAlarmProperty); }
            set { SetValue(ActiveAlarmProperty, value); }
        }

        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public Brush OuterBorderBrush
        {
            get { return (Brush)GetValue(OuterBorderBrushProperty); }
            set { SetValue(OuterBorderBrushProperty, value); }
        }

        public Thickness OuterBorderThickness
        {
            get { return (Thickness)GetValue(OuterBorderThicknessProperty); }
            set { SetValue(OuterBorderThicknessProperty, value); }
        }

        internal ControlTemplate StaticHighlightTemplate
        {
            get { return (ControlTemplate)GetValue(StaticHighlightTemplateProperty); }
            set { SetValue(StaticHighlightTemplateProperty, value); }
        }

        internal Style AnimatedHighlightStyle
        {
            get { return (Style)GetValue(AnimatedHighlightStyleProperty); }
            set { SetValue(AnimatedHighlightStyleProperty, value); }
        }

        public Appearance VisualStyle
        {
            get { return _appearance; }
            set
            {
                _appearance = value;

                // Assign visual style template associated with user-selected enum value
                Style = (Style)TryFindResource(new ComponentResourceKey(GetType(), _appearance.ToString()));
            }
        }

        public Animation AnimationStyle
        {
            get { return _animation; }
            set
            {
                _animation = value;

                // Assign animation style associated with user-selected enum value
                AnimatedHighlightStyle = (Style)TryFindResource(new ComponentResourceKey(GetType(), _animation.ToString()));
            }
        }

        static AlarmBar()
        {
            // Override layout and behavior with template definitions located in Themes\Generic.xaml
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AlarmBar), new FrameworkPropertyMetadata(typeof(AlarmBar)));
        }


        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _animationContainer = (Control)Template.FindName("PART_AnimatedHighlight", this);
        }


        // Process client's Alarm display request

        public void Display(string alarmType, string message, bool? active)
        {
            Alarm alarm = Items.Find(item => item.Type == alarmType);

            if (alarm != null)
            {
                alarm.Message = message;

                // Force bindings to update in the case where we
                // re-display the SAME Alarm, with different text
                ActiveAlarm = null;

                ActiveAlarm = alarm;

                RunAnimations(active);
            }
        }

        private void RunAnimations(bool? active)
        {
            //// This animation ALWAYS runs...
            //Storyboard baseAnimation = TryFindResource("AlarmBarFadeInFadeOut") as Storyboard;


            //// Other animations are optional...

            //if (baseAnimation != null)
            //{
            //    Storyboard overlayAnimation = _animationContainer.TryFindResource("AnimationOverlay") as Storyboard;

            //    baseAnimation.Begin(this, Template);

            //    if (overlayAnimation != null)
            //        overlayAnimation.Begin(_animationContainer, _animationContainer.Template);
            //}
            Storyboard? baseAnimation = TryFindResource("AlarmBarFadeInFadeOut") as Storyboard;
            Storyboard? overlayAnimation = _animationContainer.TryFindResource("AnimationOverlay") as Storyboard;

            if ((bool)active)
            {
                baseAnimation?.Begin(this, Template, true);
                overlayAnimation?.Begin(_animationContainer, _animationContainer.Template, true);
            }
            else if (!(bool)active)
            {
                baseAnimation?.Stop(this);
                overlayAnimation?.Stop(_animationContainer);
            }
            else
            {
                baseAnimation?.Stop(this);
                overlayAnimation?.Stop(_animationContainer);
            }
        }
    }
}
