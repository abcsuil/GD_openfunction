using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool Group0CommStatus { get; }

        public bool Group1CommStatus { get; }

        public float FlutingOpSideSensor { get; }

        public float FlutingDrSideSensor { get; }

        public float LinerOpSideSensor { get; }

        public float LinerDrSideSensor { get; }

        public float ContactPlateOpPos { get; }

        public float ContactPlateDrPos { get; }

        public float FlutingWidth { get; }

        public float LinerWidth { get; }

        public float OpSideOffset { get; }

        public float DrSideOffset { get; }

        public float GlueGrooveWidth { get; }

        public float CpOpSideSensor { get; }

        public float CpDrSideSensor { get; }

        Task WriteDrSidePlatePlus(bool value);
        Task WriteDrSidePlateMinus(bool value);
        Task WriteOpSidePlatePlus(bool value);
        Task WriteOpSidePlateMinus(bool value);
        Task WriteDrSideOffset(float value);
        Task WriteOpSideOffset(float value);
        Task WriteOneClickCalib(bool value);
    }
}
