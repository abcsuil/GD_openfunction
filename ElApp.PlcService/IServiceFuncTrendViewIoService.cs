using ElApp.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        event EventHandler TrendValuesRefreshed;

        public ushort TrendValue1 { get; }

        public ushort TrendValue2 { get; }

        public ushort TrendValue3 { get; }

        public ushort TrendValue4 { get; }

        IEnumerable<TrendModel> GetHistory(int trendNumber, DateTime start, DateTime end);
    }
}
