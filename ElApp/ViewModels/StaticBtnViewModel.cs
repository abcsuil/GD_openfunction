using ElApp.Core;
using ElApp.PlcService;
using ElApp.Shared.Events;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation.Regions;
using System;
using System.Windows;

namespace ElApp.ViewModels
{
    public class StaticBtnViewModel : NavigationViewModel
    {
        // Fields
        private bool manAutoLed;
        private bool plateFollowFluting;
        private bool plateFollowLiner;

        private readonly IEventAggregator aggregator;
        private readonly IPlcService plcService;


        //Properties
        public bool ManAutoLed
        {
            get { return manAutoLed; }
            set { SetProperty(ref manAutoLed, value); }
        }

        public bool PlateFollowFluting
        {
            get { return plateFollowFluting; }
            set { SetProperty(ref plateFollowFluting, value); }
        }

        public bool PlateFollowLiner
        {
            get { return plateFollowLiner; }
            set { SetProperty(ref plateFollowLiner, value); }
        }

        //public DelegateCommand NextCommand { get; private set; }
        //public DelegateCommand BackCommand { get; private set; }
        public DelegateCommand ResetCommand { get; private set; }
        public DelegateCommand TilingPaperCommand { get; private set; }
        public DelegateCommand BackingPaperCommand { get; private set; }


        // Ctor
        public StaticBtnViewModel(IEventAggregator aggregator, IPlcService plcService)
        {
            //NextCommand = new DelegateCommand(Next);
            //BackCommand = new DelegateCommand(Back);
            ResetCommand = new DelegateCommand(Reset);

            this.aggregator = aggregator;
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }


        // Functions
        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            ManAutoLed = this.plcService.ManAutoLed;
            PlateFollowFluting = this.plcService.PlateFollowFluting;
            PlateFollowLiner = this.plcService.PlateFollowLiner;
        }

        private void Next()
        {
            MessageModel message = new MessageModel()
            {
                Code = 200,
                Message = "前进",
                Data = "{}"
            };
            aggregator.GetEvent<MessageEvent>().Publish(message);
        }

        private void Back()
        {
            MessageModel message = new MessageModel()
            {
                Code = 201,
                Message = "返回",
                Data = "{}"
            };
            aggregator.GetEvent<MessageEvent>().Publish(message);
        }

        private void Reset()
        {
            this.plcService.WriteReset();
        }

        public void Automatic(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteManAutoOpMode(true);
        }

        public void Manual(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteManAutoOpMode(false);
        }

        public void TilingPaperOn(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteTilingPaper(true);
        }

        public void TilingPaperOff(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteTilingPaper(false);
        }

        public void BackingPaperOn(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteBackingPaper(true);
        }

        public void BackingPaperOff(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
            this.plcService.WriteBackingPaper(false);
        }
    }
}
