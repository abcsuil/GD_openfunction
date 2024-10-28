using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial interface IPlcService
    {
        public float Range32 { get; }

        public float Range31 { get; }

        public float SystemOffset31 { get; }

        public float SystemOffset32 { get; }

        public float SlowInterval31 { get; }

        public float NeuInter31 { get; }

        public float SlowInterval32 { get; }

        public float NeuInter32 { get; }

    }
}
