using ElApp.PlcService.Extensions;
using ElApp.Shared.Extensions;
using S7.Net.Types;
using System.ComponentModel.DataAnnotations;
using System.Timers;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        private static readonly S7Protocol s7Protocol = S7Protocol.GetInstance();
        private readonly System.Timers.Timer timer;
        private System.DateTime lastScanTime;

        private volatile object locker = new object();

        partial void AlarmDataRefreshValues(byte[] VB0_VB719, byte[] VB2200_2219, byte[] VB2400_2407, byte[] IB0_IB2);

        partial void GlueDamViewRefreshValues(byte[] VB0_VB719);

        partial void ServiceFuncViewRefreshValues(byte[] IB0_IB2, byte[] QB0_QB1, byte[] VB2200_2219, byte[] VB0_VB719, byte[] VB2400_2407, byte[] VB2500_2519);

        partial void ParamSettingViewRefreshValues(byte[] VB0_VB719, byte[] VB2200_2219, byte[] VB2250_2251, byte[] VB2300_2307);

        partial void ParamSetting2ViewRefreshValues(byte[] VB0_VB719);

        partial void SensorSettingViewRefreshValues(byte[] VB0_VB719);

        partial void SensorSettingTrendViewRefreshValues(byte[] VB2200_2219);

        partial void GlueDamSimulationViewRefreshValues(byte[] VB0_VB719);

        partial void HeaderViewRefreshValues(byte[] VB0_VB719, byte[] QB0_QB1);

        partial void ElTracViewRefreshValues(byte[] VB0_VB719, byte[] VB2500_2519);

        partial void StaticBtnViewRefreshValues(byte[] VB2400_2407);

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
                ScanTime = System.DateTime.Now - lastScanTime;
                RefreshValues();
                OnValuesRefreshed();
            }
            finally
            {
                timer.Start();
            }
            lastScanTime = System.DateTime.Now;
        }

        private void RefreshValues()
        {
            lock (locker)
            {
                bool readSuccess = s7Protocol.ReadFromPlc(DataItemsHelper.dataItems);
                if (readSuccess)
                {
                    var VB0_VB719 = DataItemsHelper.dataItems[0].Value as byte[];
                    var VB2200_2219 = DataItemsHelper.dataItems[1].Value as byte[];
                    var VB2250_2251 = DataItemsHelper.dataItems[2].Value as byte[];
                    var VB2300_2307 = DataItemsHelper.dataItems[3].Value as byte[];
                    var VB2400_2407 = DataItemsHelper.dataItems[4].Value as byte[];
                    var IB0_IB2 = DataItemsHelper.dataItems[5].Value as byte[];
                    var QB0_QB1 = DataItemsHelper.dataItems[6].Value as byte[];
                    var VB2500_2519 = DataItemsHelper.dataItems[7].Value as byte[];

                    GlueDamViewRefreshValues(VB0_VB719);
                    AlarmDataRefreshValues(VB0_VB719, VB2200_2219, VB2400_2407, IB0_IB2);
                    ServiceFuncViewRefreshValues(IB0_IB2, QB0_QB1, VB2200_2219, VB0_VB719, VB2400_2407, VB2500_2519);
                    ParamSettingViewRefreshValues(VB0_VB719, VB2200_2219, VB2250_2251, VB2300_2307);
                    ParamSetting2ViewRefreshValues(VB0_VB719);
                    SensorSettingViewRefreshValues(VB0_VB719);
                    SensorSettingTrendViewRefreshValues(VB2200_2219);
                    GlueDamSimulationViewRefreshValues(VB0_VB719);
                    HeaderViewRefreshValues(VB0_VB719, QB0_QB1);
                    ElTracViewRefreshValues(VB0_VB719, VB2500_2519);
                    StaticBtnViewRefreshValues(VB2400_2407);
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
