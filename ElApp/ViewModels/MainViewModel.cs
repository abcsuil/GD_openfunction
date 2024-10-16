using ElApp.PlcService;
using ElApp.Shared.Extensions;
using ElApp.Views;
using ElApp.Views.DynamicBtnView;
using ElApp.Views.WorkAreaView;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Timers;
using System.Windows;
using System.Windows.Threading;

namespace ElApp.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly IRegionManager regionManager;
        private readonly IPlcService plcService;
        private readonly System.Timers.Timer timer;


        public DelegateCommand ConnectPlcCommand { get; private set; }
        public DelegateCommand DisConnectPlcCommand { get; private set; }


        public MainViewModel(IRegionManager regionManager, IPlcService plcService)
        {
            this.regionManager = regionManager;
            this.plcService = plcService;
            this.timer = new System.Timers.Timer();
            this.timer.Interval = 3000;
            this.timer.Elapsed += OnTimerElapsed;
            this.timer.Start();

            this.regionManager.RegisterViewWithRegion("HeaderViewRegion", typeof(HeaderView));
            this.regionManager.RegisterViewWithRegion("WorkAreaViewRegion", typeof(GlueDamView));
            this.regionManager.RegisterViewWithRegion("DynamicBtnViewRegion",typeof(DynamicBtnAView));
            this.regionManager.RegisterViewWithRegion("StaticBtnViewRegion",typeof(StaticBtnView));
            this.regionManager.RegisterViewWithRegion("BtnHostViewRegion",typeof(BtnHostView));

            this.ConnectPlcCommand = new DelegateCommand(ConnectPlc);
            this.DisConnectPlcCommand = new DelegateCommand(DisconnectPlc);
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                timer.Stop();
                if (ConnectionStates.Offline == this.plcService.ConnectionState)
                {
                    ConnectPlc();
                }
            }
            finally
            {
                timer.Start();
            }
        }

        private void ConnectPlc()
        {
            this.plcService.ConnectAsync();
        }

        private void DisconnectPlc()
        {
            this.plcService.DisconnectAsync();
        }
    }
}
