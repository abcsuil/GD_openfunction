using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;

namespace ElApp.ViewModels
{
    public class BtnHostViewModel : BindableBase, INavigationAware
    {
        private readonly IRegionManager regionManager;
        private readonly IEventAggregator aggregator;

        private IRegionNavigationJournal workAreaRegionJournal = default!;
        private IRegionNavigationJournal dynamicBtnRegionJounal = default!;

        public DelegateCommand OpenACommand { get; set; }
        public DelegateCommand OpenBCommand { get; set; }

        public BtnHostViewModel(IRegionManager regionManager, IEventAggregator aggregator)
        {
            OpenACommand = new DelegateCommand(OpenA);
            OpenBCommand = new DelegateCommand(OpenB);

            this.regionManager = regionManager;
            this.aggregator = aggregator;

            this.aggregator.GetEvent<MessageEvent>().Subscribe(Next, arg => arg.Code == 200);
            this.aggregator.GetEvent<MessageEvent>().Subscribe(Back, arg => arg.Code == 201);
        }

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

        private void OpenA()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "WorkAreaAView", callback =>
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

        private void OpenB()
        {
            this.regionManager.RequestNavigate("WorkAreaViewRegion", "WorkAreaBView", callback =>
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

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
        }
    }
}
