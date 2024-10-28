using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public ushort OpSidePlatePosSim { get; private set; }

        public ushort DrSidePlateNegSim { get; private set; }

        public bool PlateFuncSimulation { get; private set; }


        // Functions
        partial void GlueDamSimulationViewIoService(byte[] VB0_VB719)
        {
            OpSidePlatePosSim = Word.FromByteArray(VB0_VB719.Skip(640).Take(2).ToArray());
            DrSidePlateNegSim = Word.FromByteArray(VB0_VB719.Skip(642).Take(2).ToArray());
            PlateFuncSimulation = Boolean.GetValue(VB0_VB719.Skip(17).Take(1).ToArray()[0], 4);
        }
    }
}
