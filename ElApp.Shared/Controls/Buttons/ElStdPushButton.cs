using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;

namespace ElApp.Shared.Controls.Buttons
{
    public delegate void PressedChangedEventHandler(object sender, bool isPressed);

    public partial class ElStdPushButton : Button
    {
        // Fields
        public event PressedChangedEventHandler PressedChanged;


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

        public static readonly DependencyProperty PressChangedOnCommandProperty =
            DependencyProperty.Register("PressChangedOnCommand", typeof(ICommand), typeof(ElStdPushButton), new PropertyMetadata(default(ICommand)));
        public static readonly DependencyProperty PressChangedOnCommandOnParameterProperty =
            DependencyProperty.Register("PressChangedOnCommandParameter", typeof(object), typeof(ElStdPushButton), new PropertyMetadata(default(object)));
        public static readonly DependencyProperty PressChangedOffCommandProperty =
            DependencyProperty.Register("PressChangedOffCommand", typeof(ICommand), typeof(ElStdPushButton), new PropertyMetadata(default(ICommand)));
        public static readonly DependencyProperty PressChangedOffCommandParameterProperty =
            DependencyProperty.Register("PressChangedOffCommandParameter", typeof(object), typeof(ElStdPushButton), new PropertyMetadata(default(object)));
        public static readonly DependencyProperty ExecuteOnPressAndReleaseProperty =
            DependencyProperty.Register("ExecuteOnPressAndRelease", typeof(bool), typeof(ElStdPushButton), new PropertyMetadata(default(bool)));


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
