using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ElApp.Shared.Controls.Buttons
{
    public partial class ElLedPushButton : Button
    {
        // Fields
        public event PressedChangedEventHandler PressedChanged;

        public static readonly DependencyProperty PressChangedOnCommandProperty =
            DependencyProperty.Register("PressChangedOnCommand", typeof(ICommand), typeof(ElLedPushButton), new PropertyMetadata(default(ICommand)));
        public static readonly DependencyProperty PressChangedOnCommandOnParameterProperty =
            DependencyProperty.Register("PressChangedOnCommandParameter", typeof(object), typeof(ElLedPushButton), new PropertyMetadata(default(object)));
        public static readonly DependencyProperty PressChangedOffCommandProperty =
            DependencyProperty.Register("PressChangedOffCommand", typeof(ICommand), typeof(ElLedPushButton), new PropertyMetadata(default(ICommand)));
        public static readonly DependencyProperty PressChangedOffCommandParameterProperty =
            DependencyProperty.Register("PressChangedOffCommandParameter", typeof(object), typeof(ElLedPushButton), new PropertyMetadata(default(object)));
        public static readonly DependencyProperty ExecuteOnPressAndReleaseProperty =
            DependencyProperty.Register("ExecuteOnPressAndRelease", typeof(bool), typeof(ElLedPushButton), new PropertyMetadata(default(bool)));
        public static readonly DependencyProperty LedProperty =
            DependencyProperty.Register("Led", typeof(bool), typeof(ElLedPushButton), new PropertyMetadata(false));


        // Properties
        public ICommand PressChangedOnCommand
        {
            get { return (ICommand)GetValue(PressChangedOnCommandProperty); }
            set { SetValue(PressChangedOnCommandProperty, value); }
        }

        public object PressChangedOnCommandParameter
        {
            get { return (object)GetValue(PressChangedOnCommandOnParameterProperty); }
            set { SetValue(PressChangedOnCommandOnParameterProperty, value); }
        }

        public ICommand PressChangedOffCommand
        {
            get { return (ICommand)GetValue(PressChangedOffCommandProperty); }
            set { SetValue(PressChangedOffCommandProperty, value); }
        }

        public object PressChangedOffCommandParameter
        {
            get { return (object)GetValue(PressChangedOffCommandParameterProperty); }
            set { SetValue(PressChangedOffCommandParameterProperty, value); }
        }

        public bool ExecuteOnPressAndRelease
        {
            get { return (bool)GetValue(ExecuteOnPressAndReleaseProperty); }
            set { SetValue(ExecuteOnPressAndReleaseProperty, value); }
        }

        public bool Led
        {
            get { return (bool)GetValue(LedProperty); }
            set { SetValue(LedProperty, value); }
        }


        // Functions
        protected override void OnIsPressedChanged(DependencyPropertyChangedEventArgs e)
        {
            OnPressedChanged();
            base.OnIsPressedChanged(e);
        }

        private void OnPressedChanged()
        {
            PressedChanged?.Invoke(this, this.IsPressed);

            // Don't execute the command on release

            if (IsPressed)
            {
                OnCommand();
            }
            else
            {
                // TODO I'm not sure if it executes on the "Release" correctly
                // try to do: click -> keep mouse down for a while -> release
                if (ExecuteOnPressAndRelease)
                {
                    OffCommand();
                }
            }
        }

        private void OnCommand()
        {
            if (null != PressChangedOnCommand && PressChangedOnCommand.CanExecute(PressChangedOnCommandParameter))
            {
                PressChangedOnCommand.Execute(PressChangedOnCommandParameter);
            }
        }

        private void OffCommand()
        {
            if (null != PressChangedOffCommand && PressChangedOffCommand.CanExecute(PressChangedOffCommandParameter))
            {
                PressChangedOffCommand.Execute(PressChangedOffCommandParameter);
            }
        }
    }
}
