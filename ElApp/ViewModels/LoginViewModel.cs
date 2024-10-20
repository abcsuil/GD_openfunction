using ElApp.Services.UserMgt;
using ElApp.Views;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ElApp.ViewModels
{
    public partial class LoginViewModel : BindableBase, IDialogAware
    {
        // Fields
        private string? userName;
        private string? password;
        private readonly LoginService loginService;


        // Properties
        public string? UserName
        {
            get { return userName; }
            set { SetProperty(ref userName, value); }
        }

        public string? Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }

        public DelegateCommand LoginCommand { get; private set; }
        public DelegateCommand CancelCommand { get; private set; }

        public DialogCloseListener RequestClose { get; }


        // Ctor
        public LoginViewModel(LoginService loginService)
        {
            this.loginService = loginService;
            LoginCommand = new DelegateCommand(Login);
            CancelCommand = new DelegateCommand(Cancel);
        }


        // Functions
        private void Login()
        {
            var ret = this.loginService.Login(userName, password);
            if (ret)
                RequestClose.Invoke(new DialogResult(ButtonResult.OK));
        }

        private void Cancel()
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.No));
        }

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
        }
    }
}
