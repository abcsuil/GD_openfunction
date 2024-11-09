using ElApp.Core;
using ElApp.Extensions.NVR;
using ElApp.Views.WorkAreaView;
using Prism.Navigation.Regions;
using System;
using System.Runtime.InteropServices;
using System.Windows.Controls;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class GlueDamMonRecViewModel : NavigationViewModel
    {
        // Fields
        private DateTime? startDate = DateTime.Now.Date;
        private DateTime? endDate = DateTime.Now.Date;


        // Properties
        public DateTime? StartDate
        {
            get { return startDate; }
            set { SetProperty(ref startDate, value); }
        }

        public DateTime? EndDate
        {
            get { return endDate; }
            set { SetProperty(ref endDate, value); }
        }
    }
}
