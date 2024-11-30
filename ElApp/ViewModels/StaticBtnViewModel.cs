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
        private bool ffBtnIsChecked;
        private bool flBtnIsChecked;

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

        public bool FfBtnIsChecked
        {
            get { return ffBtnIsChecked; }
            set { SetProperty(ref ffBtnIsChecked, value); }
        }

        public bool FlBtnIsChecked
        {
            get { return flBtnIsChecked; }
            set { SetProperty(ref flBtnIsChecked, value); }
        }

        //public DelegateCommand NextCommand { get; private set; }
        //public DelegateCommand BackCommand { get; private set; }
        public DelegateCommand ResetOnCommand { get; private set; }
        public DelegateCommand ResetOffCommand { get; private set; }
        public DelegateCommand TilingPaperCommand { get; private set; }
        public DelegateCommand BackingPaperCommand { get; private set; }


        // Ctor
        public StaticBtnViewModel(IEventAggregator aggregator, IPlcService plcService)
        {
            //NextCommand = new DelegateCommand(Next);
            //BackCommand = new DelegateCommand(Back);
            ResetOnCommand = new DelegateCommand(ResetOn);
            ResetOffCommand = new DelegateCommand(ResetOff);
            TilingPaperCommand = new DelegateCommand(TilingPaper);
            BackingPaperCommand = new DelegateCommand(BackingPaper);

            this.aggregator = aggregator;
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }

        private void TilingPaper()
        {
            if (FfBtnIsChecked)
            {
                this.plcService.WriteTilingPaper(true);
            }
            else
            {
                this.plcService.WriteTilingPaper(false);
            }
        }

        private void BackingPaper()
        {
            if (FlBtnIsChecked)
            {
                this.plcService.WriteBackingPaper(true);
            }
            else
            {
                this.plcService.WriteBackingPaper(false);
            }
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

        private void ResetOn()
        {
            this.plcService.WriteResetOn();
        }
        private void ResetOff()
        {
            this.plcService.WriteResetOff();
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

        //public void TilingPaperOn(object sender, RoutedEventArgs e)
        //{
        //    var btn = sender as ToggleBlock;
        //    this.plcService.WriteTilingPaper(true);
        //}

        //public void TilingPaperOff(object sender, RoutedEventArgs e)
        //{
        //    var btn = sender as ToggleBlock;
        //    this.plcService.WriteTilingPaper(false);
        //}

        //public void BackingPaperOn(object sender, RoutedEventArgs e)
        //{
        //    var btn = sender as ToggleBlock;
        //    this.plcService.WriteBackingPaper(true);
        //}

        //public void BackingPaperOff(object sender, RoutedEventArgs e)
        //{
        //    var btn = sender as ToggleBlock;
        //    this.plcService.WriteBackingPaper(false);
        //}
    }
}
