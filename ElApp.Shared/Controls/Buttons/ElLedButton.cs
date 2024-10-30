using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ElApp.Shared.Controls.Buttons
{
    public class ElLedButton : Button
    {
        // Fields
        public static readonly DependencyProperty LedProperty =
            DependencyProperty.Register("Led", typeof(bool), typeof(ElLedButton), new PropertyMetadata(false));


        // Properties
        public bool Led
        {
            get { return (bool)GetValue(LedProperty); }
            set { SetValue(LedProperty, value); }
        }
    }
}
