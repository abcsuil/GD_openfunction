using ElApp.Shared.Extensions;

namespace ElApp.PlcService
{
    public interface IPlcService
    {
        ConnectionStates ConnectionState { get; }

        TimeSpan ScanTime { get; }

        event EventHandler ValuesRefreshed;

        void Connect();
        void Disconnect();
        Task WriteDrSidePlatePlus();
        Task WriteDrSidePlateMinus();
        Task WriteOpSidePlatePlus();
        Task WriteOpSidePlateMinus();
        Task WriteDrSideOffset(short speed);
        Task WriteOpSideOffset(short speed);
    }
}
