using ElApp.Core;
using System;
using System.Windows.Threading;

namespace ElApp.ViewModels
{
    public class HeaderViewModel : NavigationViewModel
    {
        private string currentDate;
        private string currentTime;
        private DispatcherTimer timer;

        public HeaderViewModel()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += TimeTick;
            timer.Start();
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

        public string CurrentDate
        {
            get { return currentDate; }
            set
            {
                currentDate = value;
                RaisePropertyChanged();
            }
        }

        public string CurrentTime
        {
            get { return currentTime; }
            set
            {
                currentTime = value;
                RaisePropertyChanged();
            }
        }

    }
}
