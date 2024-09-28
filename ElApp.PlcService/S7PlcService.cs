using ElApp.Shared.Extensions;
using S7.Net;
using System.Data;
using System.Timers;
using System.Windows;

namespace ElApp.PlcService
{
    public class S7PlcService : IPlcService
    {
        private readonly Plc plc;
        private readonly System.Timers.Timer timer;
        private DateTime lastScanTime;

        private volatile object locker = new object();


        public S7PlcService()
        {
            plc = new Plc(CpuType.S7200Smart, "127.0.0.1", 0, 1);
            timer = new System.Timers.Timer();
            timer.Interval = 100;
            timer.Elapsed += OnTimerElapsed;
        }


        #region GlueDamViewIO Properties
        public bool Group0CommStatus { get; private set; }

        public bool Group1CommStatus { get; private set; }

        public float FlutingSideOpSensor { get; private set; }

        public float FlutingSideDrSensor { get; private set; }

        public float LinerSideOpSensor { get; private set; }

        public float LinerSideDrSensor { get; private set; }

        public float ContactPlateOpPos { get; private set; }

        public float ContactPlateDrPos { get; private set; }

        public float FlutingWidth { get; private set; }

        public float LinerWidth { get; private set; }

        public float OpSideOffset { get; private set; }

        public float DrSideOffset { get; private set; }

        public float GlueGrooveWidth { get; private set; }
        #endregion


        public ConnectionStates ConnectionState { get; private set; }

        public TimeSpan ScanTime { get; private set; }


        public event EventHandler ValuesRefreshed;


        public void Connect()
        {
            try
            {
                ConnectionState = ConnectionStates.Connecting;
                plc.Open();
                if (plc.IsConnected)
                {
                    ConnectionState = ConnectionStates.Online;
                    timer.Start();
                }
                else if (!plc.IsConnected)
                {
                    ConnectionState = ConnectionStates.Offline;
                    MessageBox.Show(DateTime.Now.ToString("HH:mm:ss" + "\t Connection failed!"));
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

        public void Disconnect()
        {
            if (plc.IsConnected)
            {
                timer.Stop();
                plc.Close();
                ConnectionState = ConnectionStates.Offline;
                OnValuesRefreshed();
            }
        }

        public Task WriteDrSideOffset(short speed)
        {
            throw new NotImplementedException();
        }

        public Task WriteDrSidePlateMinus()
        {
            throw new NotImplementedException();
        }

        public Task WriteDrSidePlatePlus()
        {
            throw new NotImplementedException();
        }

        public Task WriteOpSideOffset(short speed)
        {
            throw new NotImplementedException();
        }

        public Task WriteOpSidePlateMinus()
        {
            throw new NotImplementedException();
        }

        public Task WriteOpSidePlatePlus()
        {
            throw new NotImplementedException();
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

            }
        }

        private void OnValuesRefreshed()
        {
            ValuesRefreshed?.Invoke(this, new EventArgs());
        }
    }
}
