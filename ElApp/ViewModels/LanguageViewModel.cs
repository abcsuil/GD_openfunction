using ElApp.Services.Alarm;
using ElApp.Services.MsgBox;
using ElApp.Settings;
using ElApp.Shared.Events;
using HandyControl.Tools;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ElApp.ViewModels
{
    public partial class LanguageViewModel : BindableBase, IDialogAware
    {
        // Fields
        private readonly AlarmService alarmService;
        private readonly IEventAggregator eventAggregator;
        private readonly IMessageBox messageBox;

        public DialogCloseListener RequestClose { get; }

        public DelegateCommand ConfirmCommand { get; private set; }
        public DelegateCommand QuitHmiCommand { get; private set; }
        public DelegateCommand ChineseCommand { get; private set; }
        public DelegateCommand EnglishCommand { get; private set; }


        // Ctor
        public LanguageViewModel(AlarmService alarmService, IEventAggregator eventAggregator, IMessageBox messageBox)
        {
            this.alarmService = alarmService;
            this.eventAggregator = eventAggregator;
            this.messageBox = messageBox;

            ConfirmCommand = new DelegateCommand(Confirm);
            QuitHmiCommand = new DelegateCommand(QuitHMI);
            ChineseCommand = new DelegateCommand(SwitchToChinese);
            EnglishCommand = new DelegateCommand(SwitchToEnglish);
        }


        // Functions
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

        private void Confirm()
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.No));
        }

        private void QuitHMI()
        {
            string qq = ElApp.Resources.ResourceExtension.Instance.QuitQuestion;
            if (MessageBoxResult.Yes == messageBox.Show(qq, "", MessageBoxButton.YesNo, MessageBoxImage.Question))
            {
                Environment.Exit(0);
            }
        }

        private void SwitchToChinese()
        {
            ElApp.Resources.ResourceExtension.Instance.CurrentCulture = "zh-CN";

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["language"])
            {
                config.AppSettings.Settings.Add("language", "zh-CN");
            }
            else
            {
                config.AppSettings.Settings["language"].Value = "zh-CN";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ChangeLangModel message = new ChangeLangModel()
            {
                Code = 100,
            };
            this.eventAggregator.GetEvent<ChangeLangEvent>().Publish(message);

            var al = alarmService;
            al!.AddAlarmItem(AlarmSetting.AlarmItemsChinese);
        }

        private void SwitchToEnglish()
        {
            ElApp.Resources.ResourceExtension.Instance.CurrentCulture = "en-US";

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (null == config.AppSettings.Settings["language"])
            {
                config.AppSettings.Settings.Add("language", "en-US");
            }
            else
            {
                config.AppSettings.Settings["language"].Value = "en-US";
                config.Save(ConfigurationSaveMode.Modified);
            }

            ChangeLangModel message = new ChangeLangModel()
            {
                Code = 101,
            };
            this.eventAggregator.GetEvent<ChangeLangEvent>().Publish(message);

            var al = alarmService;
            al!.AddAlarmItem(AlarmSetting.AlarmItemsEnglish);
        }
    }
}
