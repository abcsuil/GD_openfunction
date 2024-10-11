using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService.Services
{
    public partial interface IPlcService
    {
        public bool Group0CommStatus { get; }

        public bool Group1CommStatus { get; }

        public float FlutingSideOpSensor { get; }

        public float FlutingSideDrSensor { get; }

        public float LinerSideOpSensor { get; }

        public float LinerSideDrSensor { get; }

        public float ContactPlateOpPos { get; }

        public float ContactPlateDrPos { get; }

        public float FlutingWidth { get; }

        public float LinerWidth { get; }

        public float OpSideOffset { get; }

        public float DrSideOffset { get; }

        public float GlueGrooveWidth { get; }

        Task WriteDrSidePlatePlus();
        Task WriteDrSidePlateMinus();
        Task WriteOpSidePlatePlus();
        Task WriteOpSidePlateMinus();
        Task WriteDrSideOffset(short speed);
        Task WriteOpSideOffset(short speed);
    }
}
