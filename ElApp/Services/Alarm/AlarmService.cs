using ElApp.Extensions.Alarm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.RightsManagement;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace ElApp.Services.Alarm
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

        public IAlarmDbWrite? alarmDbWrite = null;

        private bool firstTimeFlag = false;
        private bool trgNextAlarmFlag = false;
        bool anyAlmOn = false;

        public ObservableCollection<AlarmTextItem> RealTimeAlarmItems { get; } = new ObservableCollection<AlarmTextItem>();


        // Ctor
        public AlarmService(IAlarmDbWrite efWrite)
        {
            alarmDbWrite = efWrite;
        }


        // Functions
        public void AddAlarmItem(Func<bool> condition, string number, string alarmType, string msg)
        {
            alarmItems.Clear();
            alarmItems.Add(new AlarmConfigItem(condition, number, alarmType, msg));
        }

        public void AddAlarmItem(List<AlarmConfigItem> items)
        {
            alarmItems.Clear();
            alarmItems.AddRange(items);
        }

        public void BeginTaskRun()
        {
            if (firstTimeFlag) return;
            firstTimeFlag = true;

            Task.Factory.StartNew(async () =>
            {
                while (true)
                {
                    try
                    {
                        await Task.Delay(200);
                        AlarmProcess();
                        //Thread.Sleep(200);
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
                    //if (null == RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number && i.AlarmObject == item.AlarmObject && i.Msg == item.Msg))
                    if (null == RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number))
                    {
                        var it = new AlarmTextItem(item.Number, DateTime.Now.Date.ToString("yyyy/MM/dd"), DateTime.Now.ToString("HH:mm:ss"), item.AlarmObject, item.Msg);

                        //dispatcher.BeginInvoke(() =>
                        //{
                        //    RealTimeAlarmItems.Add(it);
                        //});
                        dispatcher.Invoke(() =>
                        {
                            RealTimeAlarmItems.Add(it);
                        });

                        alarmDbWrite?.WriteAlarmDb(it);
                        AlarmTriggerOn?.Invoke(this, new AlarmTriggerOnEventArgs(it.Msg));
                        anyAlmOn = true;
                    }
                    else
                    {
                        if (trgNextAlarmFlag)
                        {
                            var it = new AlarmTextItem(item.Number, DateTime.Now.Date.ToString("yyyy/MM/dd"), DateTime.Now.ToString("HH:mm:ss"), item.AlarmObject, item.Msg);
                            AlarmTriggerOn?.Invoke(this, new AlarmTriggerOnEventArgs(it.Msg));
                            trgNextAlarmFlag = false;
                        }
                    }
                }
                else
                {
                    //var it = RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number && i.AlarmObject == item.AlarmObject && i.Msg == item.Msg);
                    var it = RealTimeAlarmItems.FirstOrDefault(i => i.Number == item.Number);
                    if (null != it)
                    {
                        //dispatcher.BeginInvoke(() =>
                        //{
                        //    RealTimeAlarmItems.Remove(it);
                        //});
                        dispatcher.Invoke(() =>
                        {
                            RealTimeAlarmItems.Remove(it);
                        });

                        trgNextAlarmFlag = true;
                    }

                    if (0 == RealTimeAlarmItems.Count && anyAlmOn)
                    {
                        AlarmTriggerOff?.Invoke(this, new EventArgs());
                        anyAlmOn = false;
                    }

                }
            }
        }
    }
}
