using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool OpSideSensorError { get; }

        public bool DrSideSensorError { get; }

        public bool OpSideExMechLimit { get; }

        public bool DrSideExMechLimit { get; }

        public bool OpSideInMechLimit { get; }

        public bool DrSideInMechLimit { get; }

        public bool OpSideMaxLimit { get; }

        public bool OpSideMinLimit { get; }

        public bool DrSideMaxLimit { get; }

        public bool DrSideMinLimit { get; }

        public bool FlutingBreak { get; }

        public bool LinerBreak { get; }
    }
}
