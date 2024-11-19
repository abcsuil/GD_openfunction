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

        public ushort DrSidePlatePosSim { get; }

        public bool PlateFuncSimulation { get; }

        Task WriteOpSidePlatePosSim(ushort value);

        Task WriteDrSidePlatePosSim(ushort value);

        Task WritePlateFuncSimulation(bool value);

        Task WriteDrSideSimPlus(bool value);

        Task WriteDrSideSimMinus(bool value);

        Task WriteOpSideSimPlus(bool value);

        Task WriteOpSideSimMinus(bool value);
    }
}
