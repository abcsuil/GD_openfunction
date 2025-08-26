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

        partial void ElTracViewRefreshValues(byte[] VB155, byte[] VDF2500_VDF2514);
        partial void GlueDamViewRefreshValues(byte[] VDF000_VDF046, byte[] VDF250_VDF254, byte[] VDF302_VDF322, byte[] VDF388, byte[] VDF424, byte[] VDF438);

        partial void AlarmDataRefreshValues(byte[] VDF000_VDF046, byte[] VB2200_VW2224, byte[] VB2403_VB2404, byte[] IB0_IB2);

        partial void ParamSettingViewRefreshValues(byte[] VDF000_VDF046, byte[] VDF500_VDF524, byte[] VW650_VW652, byte[] VB2200_VW2224, byte[] VB2250, byte[] VDF2300_VDF2304, byte[] VDF3900);

        partial void ParamSetting2ViewRefreshValues(byte[] VW100_VW102, byte[] VW200_VW202, byte[] VDF302_VDF322);

        partial void SensorSettingViewRefreshValues(byte[] VDF000_VDF046, byte[] VDF500_VDF524);

        partial void GlueDamSimulationViewRefreshValues(byte[] VDF000_VDF046, byte[] VW640_VW642);

        partial void ServiceFuncViewRefreshValues(byte[] IB0_IB2, byte[] QB0_QB1, byte[] VB2403_VB2404, byte[] VDF2500_VDF2514);

        partial void ServiceFuncTrendViewRefreshValues(byte[] VB2200_VW2224);

        partial void HeaderViewRefreshValues(byte[] VDF000_VDF046, byte[] VW662, byte[] VB2403_VB2404);

        partial void StaticBtnViewRefreshValues(byte[] VDF000_VDF046, byte[] VB2403_VB2404);

        partial void StartDataCollection();

        public event EventHandler? ValuesRefreshed = null;


        // Properties
        public ConnectionStates ConnectionState { get; private set; }

        public TimeSpan ScanTime { get; private set; }


        // Ctor
        public S7PlcService()
        {
            timer = new System.Timers.Timer();
            timer.Interval = 500;
            timer.Elapsed += OnTimerElapsed;

            // Trend
            historyQueues = new Queue<TrendModel>[4];
            for (int i = 0; i < 4; i++)
            {
                historyQueues[i] = new Queue<TrendModel>(MaxHistoryPoints);
            }

            StartDataCollection();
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
                bool readSuccess = s7Protocol.ReadFromPlc(DataItemsHelper.dataItems, DataItemsHelper.dataItems2);
                if (readSuccess)
                {
                    var VDF000_VDF046 = DataItemsHelper.dataItems[0].Value as byte[];
                    var VW100_VW102 = DataItemsHelper.dataItems[1].Value as byte[];
                    var VW120_VW122 = DataItemsHelper.dataItems[2].Value as byte[];
                    var VB155 = DataItemsHelper.dataItems[3].Value as byte[];
                    var VDF250_VDF254 = DataItemsHelper.dataItems[4].Value as byte[];
                    var VDF302_VDF322 = DataItemsHelper.dataItems[5].Value as byte[];
                    var VDF388 = DataItemsHelper.dataItems[6].Value as byte[];
                    var VDF424 = DataItemsHelper.dataItems[7].Value as byte[];
                    var VDF438 = DataItemsHelper.dataItems[8].Value as byte[];
                    var VDF3900 = DataItemsHelper.dataItems[9].Value as byte[];

                    var VDF500_VDF524 = DataItemsHelper.dataItems2[0].Value as byte[];
                    var VW640_VW642 = DataItemsHelper.dataItems2[1].Value as byte[];
                    var VW650_VW652 = DataItemsHelper.dataItems2[2].Value as byte[];
                    var VW662 = DataItemsHelper.dataItems2[3].Value as byte[];
                    var VB2200_VW2224 = DataItemsHelper.dataItems2[4].Value as byte[];
                    var VB2250 = DataItemsHelper.dataItems2[5].Value as byte[];
                    var VDF2300_VDF2304 = DataItemsHelper.dataItems2[6].Value as byte[];
                    var VB2403_VB2404 = DataItemsHelper.dataItems2[7].Value as byte[];
                    var VDF2500_VDF2514 = DataItemsHelper.dataItems2[8].Value as byte[];
                    var IB0_IB2 = DataItemsHelper.dataItems2[9].Value as byte[];
                    var QB0_QB1 = DataItemsHelper.dataItems2[10].Value as byte[];
                    
                    ElTracViewRefreshValues(VB155, VDF2500_VDF2514);
                    GlueDamViewRefreshValues(VDF000_VDF046, VDF250_VDF254, VDF302_VDF322, VDF388, VDF424, VDF438);
                    AlarmDataRefreshValues(VDF000_VDF046, VB2200_VW2224, VB2403_VB2404, IB0_IB2);
                    ParamSettingViewRefreshValues(VDF000_VDF046, VDF500_VDF524, VW650_VW652, VB2200_VW2224, VB2250, VDF2300_VDF2304,VDF3900);
                    ParamSetting2ViewRefreshValues(VW100_VW102, VW120_VW122, VDF302_VDF322);
                    SensorSettingViewRefreshValues(VDF000_VDF046, VDF500_VDF524);
                    GlueDamSimulationViewRefreshValues(VDF000_VDF046, VW640_VW642);
                    ServiceFuncViewRefreshValues(IB0_IB2, QB0_QB1, VB2403_VB2404, VDF2500_VDF2514);
                    ServiceFuncTrendViewRefreshValues(VB2200_VW2224);
                    HeaderViewRefreshValues(VDF000_VDF046, VW662, VB2403_VB2404);
                    StaticBtnViewRefreshValues(VDF000_VDF046, VB2403_VB2404);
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
