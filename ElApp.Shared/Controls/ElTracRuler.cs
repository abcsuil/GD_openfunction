using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ElApp.Shared.Controls
{
    public class ElTracRuler : Control
    {
        // Fields
        private static RoutedCommand increaseCommand;
        private static RoutedCommand decreaseCommand;

        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(double), typeof(ElTracRuler), new UIPropertyMetadata(10.0));

        public static readonly DependencyProperty SpanIntervalProperty =
            DependencyProperty.Register("SpanInterval", typeof(double), typeof(ElTracRuler), new UIPropertyMetadata(1.0));

        public static readonly DependencyProperty MiddleMaskProperty =
            DependencyProperty.Register("MiddleMask", typeof(int), typeof(ElTracRuler), new UIPropertyMetadata(2));

        public static readonly DependencyProperty CurrentValueProperty =
            DependencyProperty.Register("CurrentValue", typeof(double), typeof(ElTracRuler), new UIPropertyMetadata(OnCurrentValueChanged));

        public static readonly DependencyProperty StartValueProperty =
            DependencyProperty.Register("StartValue", typeof(double), typeof(ElTracRuler), new UIPropertyMetadata(0.0));

        public static readonly DependencyProperty EndValueProperty =
            DependencyProperty.Register("EndValue", typeof(double), typeof(ElTracRuler), new UIPropertyMetadata(100.0));

        public static readonly DependencyProperty CurrentGeometryProperty =
            DependencyProperty.Register("CurrentGeometry", typeof(Geometry), typeof(ElTracRuler), new PropertyMetadata(Geometry.Parse("M 10,257 45,257 45,264 69,257 45,250 45,257")));

        public static readonly RoutedEvent CurrentValueChangedEvent =
            EventManager.RegisterRoutedEvent("CurrentValueChanged", RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<double>), typeof(ElTracRuler));


        // Properties
        public event RoutedPropertyChangedEventHandler<float> ValueChanged
        {
            add { AddHandler(CurrentValueChangedEvent, value); }
            remove { RemoveHandler(CurrentValueChangedEvent, value); }
        }

        public double Interval
        {
            get { return (double)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }

        public double SpanInterval
        {
            get { return (double)GetValue(SpanIntervalProperty); }
            set { SetValue(SpanIntervalProperty, value); }
        }

        public int MiddleMask
        {
            get { return (int)GetValue(MiddleMaskProperty); }
            set { SetValue(MiddleMaskProperty, value); }
        }

        public double CurrentValue
        {
            get { return (double)GetValue(CurrentValueProperty); }
            set
            {
                SetValue(CurrentValueProperty, value);
                PaintPath();
            }
        }

        public double StartValue
        {
            get { return (double)GetValue(StartValueProperty); }
            set { SetValue(StartValueProperty, value); }
        }

        public double EndValue
        {
            get { return (double)GetValue(EndValueProperty); }
            set { SetValue(EndValueProperty, value); }
        }

        public Geometry CurrentGeometry
        {
            get { return (Geometry)GetValue(CurrentGeometryProperty); }
            set { SetValue(CurrentGeometryProperty, value); }
        }

        public static RoutedCommand IncreaseCommand
        {
            get { return increaseCommand; }
        }

        public static RoutedCommand DecreaseCommand
        {
            get { return decreaseCommand; }
        }


        // Ctor
        static ElTracRuler()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ElTracRuler), new FrameworkPropertyMetadata(typeof(ElTracRuler)));

            increaseCommand = new RoutedCommand("IncreaseCommand", typeof(ElTracRuler));
            CommandManager.RegisterClassCommandBinding(typeof(ElTracRuler), new CommandBinding(increaseCommand, OnIncreaseCommand));
            decreaseCommand = new RoutedCommand("DecreaseCommand", typeof(ElTracRuler));
            CommandManager.RegisterClassCommandBinding(typeof(ElTracRuler), new CommandBinding(decreaseCommand, OnDecreaseCommand));
        }

        public ElTracRuler()
        {
            Loaded += Ruler_Loaded;
        }


        // Functions
        protected override void OnRender(DrawingContext drawingContext)
        {
            RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

            double nextLineValue = 0d;
            var oneHeight = ActualHeight / ((EndValue - StartValue) / Interval);

            for (int i = 0; i <= (EndValue - StartValue) / Interval; i++)
            {
                var numberText = new FormattedText((StartValue + i * Interval).ToString(), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Helvetica"), 10, Brushes.White, 1.0);

                drawingContext.DrawText(numberText, new Point(ActualWidth, i * oneHeight - 5));
                drawingContext.DrawLine(new Pen(new SolidColorBrush(Colors.White), 1), new Point(0, i * oneHeight), new Point(ActualWidth - 2, i * oneHeight));

                var count = Interval / SpanInterval;
                for (int j = 1; j <= count; j++)
                {
                    if (0 == j % MiddleMask)
                    {
                        drawingContext.DrawLine(new Pen(new SolidColorBrush(Colors.White), 1),
                            new Point(0, j * (oneHeight / count) + nextLineValue),
                            new Point(8, j * (oneHeight / count) + nextLineValue));
                    }
                    else
                    {
                        drawingContext.DrawLine(new Pen(new SolidColorBrush(Colors.White), 1),
                            new Point(0, j * (oneHeight / count) + nextLineValue),
                            new Point(3, j * (oneHeight / count) + nextLineValue));
                    }
                }
                nextLineValue = i * oneHeight;
            }
        }

        private static void OnCurrentValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            ElTracRuler elTracRuler = obj as ElTracRuler;
            elTracRuler.CurrentValue = Convert.ToDouble(args.NewValue);

            RoutedPropertyChangedEventArgs<double> e = new RoutedPropertyChangedEventArgs<double>((double)args.OldValue, (double)args.NewValue, CurrentValueChangedEvent);

            elTracRuler.OnCurrentValueChanged(e);
        }

        private void OnCurrentValueChanged(RoutedPropertyChangedEventArgs<double> e)
        {
            RaiseEvent(e);
        }

        private void Ruler_Loaded(object sender, RoutedEventArgs e)
        {
            PaintPath();
        }

        private void PaintPath()
        {
            var dValue = CurrentValue - StartValue;
            var oneValue = ActualHeight / (EndValue - StartValue);
            double y_Point = oneValue * dValue + ((double)Parent.GetValue(ActualHeightProperty) - ActualHeight) / 2d;

            CurrentGeometry = Geometry.Parse($"M 10,{y_Point} 45,{y_Point} 45,{y_Point - 9} 69,{y_Point} 45,{y_Point + 9} 45,{y_Point}");
        }

        private static void OnIncreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            ElTracRuler elTracRuler = sender as ElTracRuler;
            if (null != elTracRuler)
            {
                elTracRuler.OnIncrease();
            }

        }

        private void OnIncrease()
        {
            CurrentValue++;
        }

        private static void OnDecreaseCommand(object sender, ExecutedRoutedEventArgs e)
        {
            ElTracRuler elTracRuler = sender as ElTracRuler;
            if (null != elTracRuler)
            {
                elTracRuler.OnDecrease();
            }
        }

        private void OnDecrease()
        {
            CurrentValue--;
        }
    }
}
