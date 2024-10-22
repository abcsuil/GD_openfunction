using ElApp.PlcService.Extensions;
using ElApp.Shared.Extensions;
using System.Timers;
using System.Windows;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        private static readonly S7Protocol s7Protocol = S7Protocol.GetInstance();
        private readonly System.Timers.Timer timer;
        private DateTime lastScanTime;

        private volatile object locker = new object();

        partial void GlueDamViewRefreshValues(byte[] ba);
        partial void AlarmDataRefreshValues(byte[] ba1, byte[] ba2, byte[] ba3, byte[] bas4);

        public event EventHandler? ValuesRefreshed = null;


        // Properties
        public ConnectionStates ConnectionState { get; private set; }

        public TimeSpan ScanTime { get; private set; }


        // Ctor
        public S7PlcService()
        {
            timer = new System.Timers.Timer();
            timer.Interval = 100;
            timer.Elapsed += OnTimerElapsed;
        }


        // Functions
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
                    var vArray0 = DataItemsHelper.dataItems[0].Value as byte[];
                    var vArray1 = DataItemsHelper.dataItems[1].Value as byte[];
                    var vArray2 = DataItemsHelper.dataItems[2].Value as byte[];
                    var iArray3 = DataItemsHelper.dataItems[3].Value as byte[];

                    GlueDamViewRefreshValues(vArray0);
                    AlarmDataRefreshValues(vArray0, vArray1, vArray2, iArray3);
                }
                else
                {
                    ConnectionState = ConnectionStates.Offline;
                    //OnValuesRefreshed();
                }
            }
        }

        private void OnValuesRefreshed()
        {
            ValuesRefreshed?.Invoke(this, new EventArgs());
        }
    }
}
