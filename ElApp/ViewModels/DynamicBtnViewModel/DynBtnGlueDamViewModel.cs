using ElApp.Core;
using ElApp.PlcService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.ViewModels.DynamicBtnViewModel
{
    public class DynBtnGlueDamViewModel : NavigationViewModel
    {
        // Fields
        private bool oneClickCalib;

        private readonly IPlcService plcService;


        // Properties
        public bool OneClickCalib
        {
            get { return oneClickCalib; }
            set { SetProperty(ref oneClickCalib, value); }
        }


        // Ctor
        public DynBtnGlueDamViewModel(IPlcService plcService)
        {
            this.plcService = plcService;
            this.plcService.ValuesRefreshed += OnPlcServiceValuesRefreshed;
            OnPlcServiceValuesRefreshed(null, EventArgs.Empty);
        }

        private void OnPlcServiceValuesRefreshed(object? sender, EventArgs e)
        {
            OneClickCalib = plcService.OneClickCalib;
        }
    }
}
