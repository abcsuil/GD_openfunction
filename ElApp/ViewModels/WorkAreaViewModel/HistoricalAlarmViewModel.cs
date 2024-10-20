using ElApp.Core;
using ElApp.Extensions.Alarm;
using ElApp.Services.Alarm;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class HistoricalAlarmViewModel : NavigationViewModel
    {
        // Fields
        private List<AlarmTextItem>? alarmItems;
        private DateTime? startDate = DateTime.Now.Date;
        private DateTime? endDate = DateTime.Now.Date;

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


        // Ctor
        public HistoricalAlarmViewModel(IAlarmDbRead alarmEfRead)
        {
            this.alarmEfRead = alarmEfRead;
            SearchCommand = new DelegateCommand(Search);
        }

        private async void Search()
        {
            await Task.Run(() =>
            {
                AlarmItems = alarmEfRead.ReadAlarmDb(StartDate!.Value.Date.ToString("yyyy/MM/dd"), EndDate!.Value.Date.ToString("yyyy/MM/dd"));
            });
        }
    }
}
