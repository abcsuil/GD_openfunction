using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public ushort OpSidePlatePosSim { get; }

        public ushort DrSidePlateNegSim { get; }

        public bool PlateFuncSimulation { get; }
    }
}
