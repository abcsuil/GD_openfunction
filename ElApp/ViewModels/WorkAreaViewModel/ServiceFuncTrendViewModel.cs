using ElApp.Core;
using ElApp.Extensions;
using ElApp.PlcService;
using LiveCharts;
using LiveCharts.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public int index;
        private DispatcherTimer timer;

        private readonly IPlcService plcService;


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

        public int Index
        {
            get { return index; }
            set { index = value; RefreshValues(); }
        }


        // Ctor
        public ServiceFuncTrendViewModel(IPlcService plcService)
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += TimeTick;

            var mapper = Mappers.Xy<TrendModel>()
                                .X(model => model.Index)
                                .Y(model => model.Value);
            Charting.For<TrendModel>(mapper);
            Value1ChartValues = new ChartValues<TrendModel>();
            Value2ChartValues = new ChartValues<TrendModel>();
            Value3ChartValues = new ChartValues<TrendModel>();
            Value4ChartValues = new ChartValues<TrendModel>();

            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            TrendValue1 = this.plcService.TrendValue1;
            TrendValue2 = this.plcService.TrendValue2;
            TrendValue3 = this.plcService.TrendValue3;
            TrendValue4 = this.plcService.TrendValue4;
        }

        private void TimeTick(object? sender, EventArgs e)
        {
            Index++;
        }

        private void RefreshValues()
        {
            Value1ChartValues.Add(new TrendModel()
            {
                Index = this.Index,
                Value = this.TrendValue1
            });

            if (Value1ChartValues.Count > 20)
            {
                Value1ChartValues.RemoveAt(0);
            }

            Value2ChartValues.Add(new TrendModel()
            {
                Index = this.Index,
                Value = this.TrendValue2
            });

            if (Value2ChartValues.Count > 20)
            {
                Value2ChartValues.RemoveAt(0);
            }

            Value3ChartValues.Add(new TrendModel()
            {
                Index = this.Index,
                Value = this.TrendValue3
            });

            if (Value3ChartValues.Count > 20)
            {
                Value3ChartValues.RemoveAt(0);
            }

            Value4ChartValues.Add(new TrendModel()
            {
                Index = this.Index,
                Value = this.TrendValue4
            });

            if (Value4ChartValues.Count > 20)
            {
                Value4ChartValues.RemoveAt(0);
            }
        }

        public void TrendStart(object sender, RoutedEventArgs e)
        {
            timer.Start();
        }

        public void TrendStop(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }
    }
}
