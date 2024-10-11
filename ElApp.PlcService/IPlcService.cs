using ElApp.Shared.Extensions;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        ConnectionStates ConnectionState { get; }

        TimeSpan ScanTime { get; }

        event EventHandler ValuesRefreshed;

        void ConnectAsync();

        void DisconnectAsync();

        
    }
}
