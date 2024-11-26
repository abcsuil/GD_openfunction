using S7.Net;
using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Properties
        public ushort OpSidePlatePosSim { get; private set; }

        public ushort DrSidePlatePosSim { get; private set; }

        public bool PlateFuncSimulation { get; private set; }


        // Functions
        partial void GlueDamSimulationViewRefreshValues(byte[] VDF000_VDF046, byte[] VW640_VW642)
        {
            OpSidePlatePosSim = Word.FromByteArray(VW640_VW642.Skip(0).Take(2).ToArray());
            DrSidePlatePosSim = Word.FromByteArray(VW640_VW642.Skip(2).Take(2).ToArray());
            PlateFuncSimulation = Boolean.GetValue(VDF000_VDF046.Skip(17).Take(1).ToArray()[0], 4);
        }

        public Task WriteOpSidePlatePosSim(ushort value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 640, value, -1);
            });
        }

        public Task WriteDrSidePlatePosSim(ushort value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 642, value, -1);
            });
        }

        public Task WritePlateFuncSimulation(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 17, value, 4);
            });
        }

        public Task WriteDrSideSimPlus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 428, value, 2);
            });
        }

        public Task WriteDrSideSimMinus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 428, value, 3);
            });
        }

        public Task WriteOpSideSimPlus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 428, value, 0);
            });
        }

        public Task WriteOpSideSimMinus(bool value)
        {
            return Task.Run(() =>
            {
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 428, value, 1);
            });
        }
    }
}
