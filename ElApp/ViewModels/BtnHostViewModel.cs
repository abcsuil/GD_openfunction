using ElApp.Core;
using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;

namespace ElApp.ViewModels
{
    public class BtnHostViewModel : NavigationViewModel
    {
        // Fields
        private readonly IRegionManager regionManager;
        private readonly IEventAggregator aggregator;

        private IRegionNavigationJournal workAreaRegionJournal = default!;
        private IRegionNavigationJournal dynamicBtnRegionJounal = default!;


        // Properties
        public DelegateCommand OpenGlueDamViewCommand { get; set; }
        public DelegateCommand OpenRealTimeAlarmViewCommand { get; set; }
        public DelegateCommand OpenHistoricalAlarmViewCommand { get; set; }


        // Ctor
        public BtnHostViewModel(IRegionManager regionManager, IEventAggregator aggregator)
        {
            OpenGlueDamViewCommand = new DelegateCommand(OpenGlueDamView);
            OpenRealTimeAlarmViewCommand = new DelegateCommand(OpenRealTimeAlarmView);
            OpenHistoricalAlarmViewCommand = new DelegateCommand(OpenHistoricalAlarmView);

            this.regionManager = regionManager;
            this.aggregator = aggregator;

            this.aggregator.GetEvent<MessageEvent>().Subscribe(Next, arg => arg.Code == 200);
            this.aggregator.GetEvent<MessageEvent>().Subscribe(Back, arg => arg.Code == 201);
        }


        // Functions
        private void Next(MessageModel model)
        {
            if (workAreaRegionJournal != null
                && workAreaRegionJournal.CanGoForward
                && dynamicBtnRegionJounal.CanGoForward)
            {
                workAreaRegionJournal.GoForward();
                dynamicBtnRegionJounal.GoForward();
            }
        }

        private void Back(MessageModel model)
        {
            if (workAreaRegionJournal != null
                && workAreaRegionJournal.CanGoBack
                && dynamicBtnRegionJounal.CanGoBack)
            {
                workAreaRegionJournal.GoBack();
                dynamicBtnRegionJounal.GoBack();
            }
        }

        private void OpenGlueDamView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "GlueDamView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnAView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenRealTimeAlarmView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "RealTimeAlarmView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

        private void OpenHistoricalAlarmView()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "HistoricalAlarmView", callback =>
            {
                if (callback.Success)
                {
                    workAreaRegionJournal = callback.Context.NavigationService.Journal;
                }
            });
            this.regionManager.RequestNavigate("DynamicBtnViewRegion", "DynamicBtnBView", callback =>
            {
                if (callback.Success)
                {
                    dynamicBtnRegionJounal = callback.Context.NavigationService.Journal;
                }
            });
        }

    }
}
