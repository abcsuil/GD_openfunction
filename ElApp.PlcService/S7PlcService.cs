using ElApp.PlcService.Extensions;
using ElApp.Shared.Extensions;
using System.Timers;
using System.Windows;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        private static readonly S7Protocol s7Protocol = S7Protocol.GetInstance();
        private readonly System.Timers.Timer timer;
        private DateTime lastScanTime;

        private volatile object locker = new object();

        partial void GlueDamViewRefreshValues(byte[] ba);


        public S7PlcService()
        {
            timer = new System.Timers.Timer();
            timer.Interval = 100;
            timer.Elapsed += OnTimerElapsed;
        }


        public ConnectionStates ConnectionState { get; private set; }


        public TimeSpan ScanTime { get; private set; }


        public event EventHandler? ValuesRefreshed = null;


        public async void ConnectAsync()
        {
            try
            {
                ConnectionState = ConnectionStates.Connecting;
                bool isConnected = await s7Protocol.ConnectToPlcAsync();
                if (isConnected)
                {
                    ConnectionState = ConnectionStates.Online;
                    timer.Start();
                }
                else
                {
                    ConnectionState = ConnectionStates.Offline;
                }
                OnValuesRefreshed();
            }
            catch
            {
                ConnectionState = ConnectionStates.Offline;
                OnValuesRefreshed();
                throw;
            }
        }


        public async void DisconnectAsync()
        {
            bool isDisconnected = await s7Protocol.DisconnectFromPlcAsync();
            if (isDisconnected)
            {
                timer.Stop();
                ConnectionState = ConnectionStates.Offline;
                OnValuesRefreshed();
            }
        }


        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                timer.Stop();
                ScanTime = DateTime.Now - lastScanTime;
                RefreshValues();
                OnValuesRefreshed();
            }
            finally
            {
                timer.Start();
            }
            lastScanTime = DateTime.Now;
        }


        private void RefreshValues()
        {
            lock (locker)
            {
                bool readSuccess = s7Protocol.ReadFromPlc(DataItemsHelper.dataItems);
                if (readSuccess)
                {
                    var vArray = DataItemsHelper.dataItems[0].Value as byte[];

                    GlueDamViewRefreshValues(vArray);
                }
                else
                {
                    ConnectionState = ConnectionStates.Offline;
                    OnValuesRefreshed();
                }
            }
        }


        private void OnValuesRefreshed()
        {
            ValuesRefreshed?.Invoke(this, new EventArgs());
        }
    }
}
