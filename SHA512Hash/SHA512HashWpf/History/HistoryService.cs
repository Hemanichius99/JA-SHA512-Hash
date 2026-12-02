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
            var algo = new AlgoRecord(method, timeInMilliseconds, threads);
            History.Add(algo);

            if ((algo.Lp + 1) % 6 == 0 && algo.Lp > 1)
            {
                History.Add(meanOfLast(5)); // TODO ma miec inne tlo w widoku: ciemniejsze
            }
        }
        public void Clear() => History.Clear();

        private AlgoRecord meanOfLast(int x)
        {
            int count = History.Count;
            float sumTime = 0;

            for (int i = count - x; i < count; i++)
            {
                sumTime += History[i].TimeInMilliseconds;
            }

            float meanTime = sumTime / x;

            return new AlgoRecord("Srednia z ostatnich 5", meanTime, 0); // TODO w widoku niech się wyświetli '-' jako liczba watkow
        }
    }
}