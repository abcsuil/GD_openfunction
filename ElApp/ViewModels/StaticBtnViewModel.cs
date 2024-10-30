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
        private readonly IEventAggregator aggregator;
        private readonly IPlcService plcService;
        public DelegateCommand NextCommand { get; private set; }
        public DelegateCommand BackCommand { get; private set; }

        // Only for test
        private bool test;

        public bool Test
        {
            get { return test; }
            set { SetProperty(ref test, value); }
        }


        // Ctor
        public StaticBtnViewModel(IEventAggregator aggregator, IPlcService plcService)
        {
            NextCommand = new DelegateCommand(Next);
            BackCommand = new DelegateCommand(Back);

            this.aggregator = aggregator;
            this.plcService = plcService;

            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            
        }


        // Functions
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

        public void Automatic(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
        }

        public void Manual(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleBlock;
        }
    }
}
