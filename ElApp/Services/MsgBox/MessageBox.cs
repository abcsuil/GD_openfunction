using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ElApp.Services.MsgBox
{
    public class MessageBox : IMessageBox
    {
        public MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton boxButton, MessageBoxImage boxImage)
        {
            return HandyControl.Controls.MessageBox.Show(messageBoxText, caption, boxButton, boxImage);
        }

        public MessageBoxResult Ask(string messageBoxText, string caption = null)
        {
            return HandyControl.Controls.MessageBox.Ask(messageBoxText, caption);
        }

        public MessageBoxResult Error(string messageBoxText, string caption = null)
        {
            return HandyControl.Controls.MessageBox.Error(messageBoxText, caption);
        }

        public MessageBoxResult Fatal(string mesageBoxText, string caption = null)
        {
            return HandyControl.Controls.MessageBox.Fatal(mesageBoxText, caption);
        }

        public MessageBoxResult Info(string messageBoxText, string caption = null)
        {
            return HandyControl.Controls.MessageBox.Info(messageBoxText, caption);
        }
    }
}
