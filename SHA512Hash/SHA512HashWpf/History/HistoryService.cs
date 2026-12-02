using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SHA512HashWpf.History
{
    public class HistoryService
    {
        public ObservableCollection<AlgoRecord> History { get; } = new();

        public void Add(string method, float timeInMilliseconds, int threads)
        {
            History.Add(new AlgoRecord(method, timeInMilliseconds, threads));
        }

        public void Clear() => History.Clear();
    }
}
