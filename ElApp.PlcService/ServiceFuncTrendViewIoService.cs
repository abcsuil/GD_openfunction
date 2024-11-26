using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public ushort TrendValue1 { get; private set; }

        public ushort TrendValue2 { get; private set; }

        public ushort TrendValue3 { get; private set; }

        public ushort TrendValue4 { get; private set; }


        // Functions
        partial void ServiceFuncTrendViewRefreshValues(byte[] VB2200_VW2214)
        {
            TrendValue1 = Word.FromByteArray(VB2200_VW2214.Skip(4).Take(2).ToArray());
            TrendValue2 = Word.FromByteArray(VB2200_VW2214.Skip(6).Take(2).ToArray());
            TrendValue3 = Word.FromByteArray(VB2200_VW2214.Skip(8).Take(2).ToArray());
            TrendValue4 = Word.FromByteArray(VB2200_VW2214.Skip(10).Take(2).ToArray());
        }
    }
}
