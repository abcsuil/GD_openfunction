using ElApp.Shared.Extensions;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        event EventHandler ValuesRefreshed;

        ConnectionStates ConnectionState { get; }

        TimeSpan ScanTime { get; }

        void ConnectAsync();

        void DisconnectAsync();
    }
}
