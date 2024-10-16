using ElApp.Core;
using ElApp.PlcService;
using ElApp.Shared.Extensions;
using System;
using System.Windows.Threading;

namespace ElApp.ViewModels
{
    public class HeaderViewModel : NavigationViewModel
    {
        private string? currentDate;
        private string? currentTime;
        private DispatcherTimer timer;
        private ConnectionStates plcConnectionState;
        private int plcScanTime;
        
        private readonly IPlcService plcService;

        public string? CurrentDate
        {
            get { return currentDate; }
            set
            {
                currentDate = value;
                RaisePropertyChanged();
            }
        }

        public string? CurrentTime
        {
            get { return currentTime; }
            set
            {
                currentTime = value;
                RaisePropertyChanged();
            }
        }

        public ConnectionStates PlcConnectionState
        {
            get { return plcConnectionState; }
            set { SetProperty(ref plcConnectionState, value); }
        }

        public int PlcScanTime
        {
            get { return plcScanTime; }
            set { SetProperty(ref plcScanTime, value); }
        }

        public HeaderViewModel(IPlcService plcservice)
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += TimeTick;
            timer.Start();

            this.plcService = plcservice;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            PlcConnectionState = this.plcService.ConnectionState;
            PlcScanTime = (int)this.plcService.ScanTime.TotalMilliseconds;
        }

        private void TimeTick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            CurrentDate = DateTime.Now.ToString("yyyy/MM/dd");
            CurrentTime = DateTime.Now.ToString("HH:mm:ss");
        }

    }
}
