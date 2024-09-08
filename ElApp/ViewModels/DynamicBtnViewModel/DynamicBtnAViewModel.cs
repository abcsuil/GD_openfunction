using Prism.Mvvm;
using Prism.Navigation;
using Prism.Navigation.Regions;

namespace ElApp.ViewModels
{
    public class DynamicBtnAViewModel : BindableBase, INavigationAware
    {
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
