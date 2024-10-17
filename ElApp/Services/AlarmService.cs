using ElApp.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.RightsManagement;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace ElApp.Services
{
    public class AlarmTriggerOnEventArgs : EventArgs
    {
        // Properties
        public string Msg { get; set; }

        // Ctor
        public AlarmTriggerOnEventArgs(string message)
        {
            Msg = message;
        }
    }

    public class AlarmService
    {
        // Fields
        public event EventHandler<AlarmTriggerOnEventArgs> AlarmTriggerOn;
        public event EventHandler AlarmTriggerOff;

        private List<AlarmConfigItem> alarmItems = new List<AlarmConfigItem>();

        private Dispatcher dispatcher = Application.Current.Dispatcher;

        public IAlarmEfWrite? alarmEfWrite = null;

        bool firstTimeFlag = false;

        public ObservableCollection<AlarmTextItem> RealTimeAlarmItems { get; } = new ObservableCollection<AlarmTextItem>();

        // Ctor
        public AlarmService(IAlarmEfWrite efWrite)
        {
            alarmEfWrite = efWrite;
        }

        // Functions
        public void AddAlarmItem(Func<bool> condition, string number, string alarmType, string msg)
        {
            alarmItems.Add(new AlarmConfigItem(condition, number, alarmType, msg));
        }

        public void AddAlarmItem(List<AlarmConfigItem> items)
        {
            alarmItems.AddRange(items);
        }

        public void BeginTaskRun()
        {
            if (firstTimeFlag) return;
            firstTimeFlag = true;

            Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    try
                    {
                        AlarmProcess();
                        Thread.Sleep(10);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }, TaskCreationOptions.LongRunning);

        }

        private void AlarmProcess()
        {
            foreach (var item in alarmItems)
            {
                if (item.Condition.Invoke())
                {
                    if (null == RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number && i.AlarmObject == item.AlarmObject && i.Msg == item.Msg))
                    {
                        var it = new AlarmTextItem(item.Number, DateTime.Now.Date.ToString("yyyy/MM/dd"), DateTime.Now.ToString("HH:mm:ss"), item.AlarmObject, item.Msg);

                        dispatcher.BeginInvoke(() =>
                        {
                            RealTimeAlarmItems.Add(it);
                        });

                        alarmEfWrite?.WriteAlarmEf(it);
                        AlarmTriggerOn?.Invoke(this, new AlarmTriggerOnEventArgs(it.Msg));
                    }

                }
                else
                {
                    var it = RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number && i.AlarmObject == item.AlarmObject && i.Msg == item.Msg);
                    if (null != it)
                    {
                        dispatcher.BeginInvoke(() =>
                        {
                            RealTimeAlarmItems.Remove(it);
                        });
                    }

                    if (RealTimeAlarmItems.Count == 0)
                        AlarmTriggerOff?.Invoke(this, new EventArgs());
                }
            }
        }
    }
}
