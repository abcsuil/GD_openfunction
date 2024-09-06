using ElApp.Shared.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;

namespace ElApp.ViewModels
{
    public class StaticBtnViewModel : BindableBase, INavigationAware
    {
        private readonly IEventAggregator aggregator;
        public DelegateCommand NextCommand { get; private set; }
        public DelegateCommand BackCommand { get; private set; }

        public StaticBtnViewModel(IEventAggregator aggregator)
        {
            NextCommand = new DelegateCommand(Next);
            BackCommand = new DelegateCommand(Back);

            this.aggregator = aggregator;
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
