using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public bool BtnLedElCusMode { get; }

        public bool FfBtnIsChecked { get; }

        public bool FlBtnIsChecked { get; }

        Task WriteResetOn();

        Task WriteResetOff();

        Task WriteTilingPaper(bool value);

        Task WriteBackingPaper(bool value);

        Task WriteManAutoOpMode(bool value);

        Task WriteElCusMode(bool value);
    }
}
