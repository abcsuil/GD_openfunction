using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public interface IPlcService
    {
        ConnectionState ConnectionState { get; }

        #region GlueDamViewIO
        bool Group0CommStatus { get; }
        bool Group1CommStatus { get; }
        Single FlutingSideOpSensor { get; }
        Single FlutingSideDrSensor { get; }
        Single LinerSideOpSensor { get; }
        Single LinerSideDrSensor { get; }
        Single ContactPlateOpPos { get; }
        Single ContactPlateDrPos { get; }
        Single FlutingWidth { get; }
        Single LinerWidth { get; }
        Single OpSideOffset {  get; }
        Single DrSideOffset { get; }
        #endregion

        TimeSpan ScanTime { get; }

        event EventHandler ValuesRefreshed;

        void Connect();
        void Disconnect();

    }
}
