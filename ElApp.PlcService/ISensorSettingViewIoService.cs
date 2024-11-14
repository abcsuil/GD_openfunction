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

        public float FixedLength31 { get; }

        public float FixedLength32 { get; }

        public float SlowInterval31 { get; }

        public float NeuInter31 { get; }

        public float SlowInterval32 { get; }

        public float NeuInter32 { get; }

        Task WriteRange32(float value);

        Task WriteRange31(float value);

        Task WriteSystemOffset32(float value);

        Task WriteSystemOffset31(float value);

        Task WriteFixedLength32(float value);

        Task WriteFixedLength31(float value);

        Task WriteSlowInterval32(float value);

        Task WriteSlowInterval31(float value);

        Task WriteNeuInter32(float value);

        Task WriteNeuInter31(float value);




    }
}
