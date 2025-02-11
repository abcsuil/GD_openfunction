using ElApp.Core;
using ElApp.PlcService;
using ElApp.Shared.Extensions;
using LiveCharts;
using LiveCharts.Configurations;
using Prism.Commands;
using System;
using System.Windows;
using System.Windows.Threading;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ServiceFuncTrendViewModel : NavigationViewModel
    {
        // Fields
        private ushort trendValue1;
        private ushort trendValue2;
        private ushort trendValue3;
        private ushort trendValue4;
        private DispatcherTimer timer;
        private DateTime startTime;
        private DateTime endTime;

        private readonly IPlcService plcService;

        private DelegateCommand loadHistoryCommand;

        // Properties
        public ushort TrendValue1
        {
            get { return trendValue1; }
            set { SetProperty(ref trendValue1, value); }
        }

        public ushort TrendValue2
        {
            get { return trendValue2; }
            set { SetProperty(ref trendValue2, value); }
        }

        public ushort TrendValue3
        {
            get { return trendValue3; }
            set { SetProperty(ref trendValue3, value); }
        }

        public ushort TrendValue4
        {
            get { return trendValue4; }
            set { SetProperty(ref trendValue4, value); }
        }

        public ChartValues<TrendModel> Value1ChartValues { get; set; }

        public ChartValues<TrendModel> Value2ChartValues { get; set; }

        public ChartValues<TrendModel> Value3ChartValues { get; set; }

        public ChartValues<TrendModel> Value4ChartValues { get; set; }

        public DateTime StartTime
        {
            get => startTime;
            set
            {
                var now = DateTime.Now;
                var limitTime = now.AddHours(-8);

                if (value > now || value < limitTime) return;

                //if (EndTime != default && (EndTime - value).TotalMinutes > 10) return;

                if (SetProperty(ref startTime, value))
                {
                    var newEndTime = startTime.AddMinutes(5);
                    newEndTime = newEndTime > now ? now : newEndTime;

                    EndTime = newEndTime;
                }
            }
        }

        public DateTime EndTime
        {
            get => endTime;
            set
            {
                var now = DateTime.Now;

                if (value > now || value < StartTime) return;

                if (StartTime != default && (value - StartTime).TotalMinutes > 5) return;

                SetProperty(ref endTime, value);
            }
        }

        public Func<double, string> DateTimeFormatter { get; }

        public double XAxisMin { get; private set; }

        public double XAxisMax { get; private set; }

        public DelegateCommand LoadHistoryCommand =>
            loadHistoryCommand ?? (loadHistoryCommand = new DelegateCommand(LoadHistory));


        // Ctor
        public ServiceFuncTrendViewModel(IPlcService plcService)
        {
            var mapper = Mappers.Xy<TrendModel>()
                                .X(model => model.TimeStamp.Ticks)
                                .Y(model => model.Value);
            Charting.For<TrendModel>(mapper);

            Value1ChartValues = new ChartValues<TrendModel>();
            Value2ChartValues = new ChartValues<TrendModel>();
            Value3ChartValues = new ChartValues<TrendModel>();
            Value4ChartValues = new ChartValues<TrendModel>();

            DateTimeFormatter = value => new DateTime((long)value).ToString("HH:mm:ss");
            XAxisMin = DateTime.Now.AddSeconds(-60).Ticks;
            XAxisMax = DateTime.Now.Ticks;

            StartTime = DateTime.Now.AddMinutes(-5);
            EndTime = DateTime.Now;

            SetupTimer();

            this.plcService = plcService;
            this.plcService.TrendValuesRefreshed += OnPlcServiceTrendValuesRefreshed;
            OnPlcServiceTrendValuesRefreshed(null, EventArgs.Empty);
        }


        // Functions
        private void OnPlcServiceTrendValuesRefreshed(object? sender, EventArgs e)
        {
            TrendValue1 = plcService.TrendValue1;
            TrendValue2 = plcService.TrendValue2;
            TrendValue3 = plcService.TrendValue3;
            TrendValue4 = plcService.TrendValue4;
        }

        private void SetupTimer()
        {
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) => UpdateChartData();
        }

        private void UpdateChartData()
        {
            var now = DateTime.Now;

            AddDataPoint(Value1ChartValues, TrendValue1, now);
            AddDataPoint(Value2ChartValues, TrendValue2, now);
            AddDataPoint(Value3ChartValues, TrendValue3, now);
            AddDataPoint(Value4ChartValues, TrendValue4, now);

            XAxisMin = now.AddSeconds(-60).Ticks;
            XAxisMax = now.Ticks;
            RaisePropertyChanged(nameof(XAxisMin));
            RaisePropertyChanged(nameof(XAxisMax));
        }

        private void AddDataPoint(ChartValues<TrendModel> series, ushort value, DateTime timestamp)
        {
            if (series.Count >= 30)
            {
                series.RemoveAt(0);
            }
            series.Add(new TrendModel { TimeStamp = timestamp, Value = value });
        }

        public void LoadHistoryData(DateTime start, DateTime end)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {
                var data1 = plcService.GetHistory(1, start, end);
                Value1ChartValues.Clear();
                Value1ChartValues.AddRange(data1);

                var data2 = plcService.GetHistory(2, start, end);
                Value2ChartValues.Clear();
                Value2ChartValues.AddRange(data2);

                var data3 = plcService.GetHistory(3, start, end);
                Value3ChartValues.Clear();
                Value3ChartValues.AddRange(data3);

                var data4 = plcService.GetHistory(4, start, end);
                Value4ChartValues.Clear();
                Value4ChartValues.AddRange(data4);


                XAxisMin = start.Ticks;
                XAxisMax = end.Ticks;
                RaisePropertyChanged(nameof(XAxisMin));
                RaisePropertyChanged(nameof(XAxisMax));
            });
        }

        public void TrendStart()
        {
            Value1ChartValues.Clear();
            Value2ChartValues.Clear();
            Value3ChartValues.Clear();
            Value4ChartValues.Clear();

            timer.Start();
        }

        public void TrendStop()
        {
            timer.Stop();

            Value1ChartValues.Clear();
            Value2ChartValues.Clear();
            Value3ChartValues.Clear();
            Value4ChartValues.Clear();
        }

        private void LoadHistory()
        {
            LoadHistoryData(StartTime, EndTime);
        }
    }
}
