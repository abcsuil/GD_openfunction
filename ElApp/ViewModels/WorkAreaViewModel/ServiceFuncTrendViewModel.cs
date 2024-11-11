using ElApp.Core;
using ElApp.PlcService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class ServiceFuncTrendViewModel : NavigationViewModel
    {
        // Fields
        private ushort trendValue1;
        private ushort trendValue2;
        private ushort trendValue3;
        private ushort trendValue4;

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


        // Ctor
        public ServiceFuncTrendViewModel(IPlcService plcService)
        {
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
    }
}
