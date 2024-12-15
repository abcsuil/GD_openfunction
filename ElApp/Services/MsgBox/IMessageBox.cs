using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ElApp.Services.MsgBox
{
    public interface IMessageBox
    {
        MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton boxButton, MessageBoxImage boxImage);

        MessageBoxResult Ask(string messageBoxText, string caption = null);

        MessageBoxResult Error(string messageBoxText, string caption = null);

        MessageBoxResult Fatal(string mesageBoxText, string caption = null);

        MessageBoxResult Info(string messageBoxText, string caption = null);
    }
}
