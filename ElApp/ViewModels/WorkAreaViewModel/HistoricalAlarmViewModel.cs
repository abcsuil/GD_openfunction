using ElApp.Extensions.Alarm;
using ElApp.Services.Alarm;
using HandyControl.Tools;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class HistoricalAlarmViewModel : BindableBase, INavigationAware
    {
        // Fields
        private List<AlarmTextItem>? alarmItems;
        private DateTime? startDate = DateTime.Now.Date;
        private DateTime? endDate = DateTime.Now.Date;
        private string cultrueString;

        private IAlarmDbRead alarmEfRead;


        // Properties
        public DelegateCommand SearchCommand { get; private set; }

        public List<AlarmTextItem>? AlarmItems
        {
            get { return alarmItems; }
            set { SetProperty(ref alarmItems, value); }
        }

        public DateTime? StartDate
        {
            get { return startDate; }
            set { SetProperty(ref startDate, value); }
        }

        public DateTime? EndDate
        {
            get { return endDate; }
            set { SetProperty(ref endDate, value); }
        }

        public string CultrueString
        {
            get { return cultrueString; }
            set { SetProperty(ref cultrueString, value); }
        }


        // Ctor
        public HistoricalAlarmViewModel(IAlarmDbRead alarmEfRead)
        {
            this.alarmEfRead = alarmEfRead;

            SearchCommand = new DelegateCommand(Search);
        }


        // Functions
        private async void Search()
        {
            await Task.Run(() =>
            {
                AlarmItems = alarmEfRead.ReadAlarmDb(StartDate!.Value.Date.ToString("yyyy/MM/dd"), EndDate!.Value.Date.ToString("yyyy/MM/dd"));
            });
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //CultrueString = config.AppSettings.Settings["language"].Value;

            StartDate = DateTime.Now.Date;
            EndDate = DateTime.Now.Date;
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
        }
    }
}
