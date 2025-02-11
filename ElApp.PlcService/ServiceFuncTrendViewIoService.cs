using ElApp.Shared.Extensions;
using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        private const int MaxHistoryPoints = 14400;
        private readonly Queue<TrendModel>[] historyQueues;
        public event EventHandler? TrendValuesRefreshed = null;


        // Properties
        public ushort TrendValue1 { get; private set; }

        public ushort TrendValue2 { get; private set; }

        public ushort TrendValue3 { get; private set; }

        public ushort TrendValue4 { get; private set; }


        // Functions
        partial void ServiceFuncTrendViewRefreshValues(byte[] VB2200_VW2224)
        {
            TrendValue1 = Word.FromByteArray(VB2200_VW2224.Skip(4).Take(2).ToArray());
            TrendValue2 = Word.FromByteArray(VB2200_VW2224.Skip(6).Take(2).ToArray());
            TrendValue3 = Word.FromByteArray(VB2200_VW2224.Skip(8).Take(2).ToArray());
            TrendValue4 = Word.FromByteArray(VB2200_VW2224.Skip(10).Take(2).ToArray());
        }

        partial void StartDataCollection()
        {
            var trendTimer = new System.Timers.Timer(2000);
            trendTimer.Elapsed += (s, e) =>
            {
                var now = System.DateTime.Now;
                UpdateValue(0, TrendValue1, now);
                UpdateValue(1, TrendValue2, now);
                UpdateValue(2, TrendValue3, now);
                UpdateValue(3, TrendValue4, now);

                TrendValuesRefreshed?.Invoke(this, EventArgs.Empty);
            };
            trendTimer.Start();
        }

        private void UpdateValue(int queueIndex, ushort value, System.DateTime timestamp)
        {
            var queue = historyQueues[queueIndex];
            queue.Enqueue(new TrendModel { TimeStamp = timestamp, Value = value });

            while (queue.Count > MaxHistoryPoints)
            {
                queue.Dequeue();
            }
        }

        public IEnumerable<TrendModel> GetHistory(int trendNumber, System.DateTime start, System.DateTime end)
        {
            var queue = historyQueues[trendNumber - 1];
            return queue.Where(item => item.TimeStamp >= start && item.TimeStamp <= end)
                .OrderBy(item => item.TimeStamp)
                .ToList();
        }
    }
}
