using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool ManAutoLed { get; }

        public bool PlateFollowFluting { get; }

        public bool PlateFollowLiner { get; }

        public ushort CustomPopup { get; }
    }
}
