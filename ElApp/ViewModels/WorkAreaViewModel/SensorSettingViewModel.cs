using ElApp.Core;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public class SensorSettingViewModel : NavigationViewModel
    {
        // Fields
        private float range32;
        private float range31;
        private float cpOpSideSensor;
        private float cpDrSideSensor;
        private float systemOffset31;
        private float systemOffset32;
        private float slowInterval31;
        private float neuInter31;
        private float slowInterval32;
        private float neuInter32;


        // Properties
        public float Range32
        {
            get { return range32; }
            set { SetProperty(ref range32, value); }
        }

        public float Range31
        {
            get { return range31; }
            set { SetProperty(ref range31, value); }
        }

        public float CpOpSideSensor
        {
            get { return cpOpSideSensor; }
            set { SetProperty(ref cpOpSideSensor, value); }
        }

        public float CpDrSideSensor
        {
            get { return cpDrSideSensor; }
            set { SetProperty(ref cpDrSideSensor, value); }
        }

        public float SystemOffset31
        {
            get { return systemOffset31; }
            set { SetProperty(ref systemOffset31, value); }
        }

        public float SystemOffset32
        {
            get { return systemOffset32; }
            set { SetProperty(ref systemOffset32, value); }
        }

        public float SlowInterval31
        {
            get { return slowInterval31; }
            set { SetProperty(ref slowInterval31, value); }
        }

        public float NeuInter31
        {
            get { return neuInter31; }
            set { SetProperty(ref neuInter31, value); }
        }

        public float SlowInterval32
        {
            get { return slowInterval32; }
            set { SetProperty(ref slowInterval32, value); }
        }

        public float NeuInter32
        {
            get { return neuInter32; }
            set { SetProperty(ref neuInter32, value); }
        }



    }
}
