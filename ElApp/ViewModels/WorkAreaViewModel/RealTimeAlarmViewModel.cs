using ElApp.Core;
using ElApp.Extensions.Alarm;
using ElApp.Services.Alarm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class RealTimeAlarmViewModel : NavigationViewModel
    {
        // Fields
        private readonly AlarmService alarmService;
        private ObservableCollection<AlarmTextItem> realTimeAlarmItems;

        // Properties
        public ObservableCollection<AlarmTextItem> RealTimeAlarmItems
        {
            get { return realTimeAlarmItems; }
            set { SetProperty(ref realTimeAlarmItems, value); }
        }

        // Ctor
        public RealTimeAlarmViewModel(AlarmService alarmService)
        {
            this.alarmService = alarmService;
            this.realTimeAlarmItems = this.alarmService.RealTimeAlarmItems;
        }


    }
}
