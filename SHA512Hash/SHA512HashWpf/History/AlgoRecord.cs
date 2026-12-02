using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace SHA512HashWpf.History
{
    public record AlgoRecord(
        int Lp,
        string Method,
        float TimeInMilliseconds,
        int NumberOfThreads
        )
    {
        private static readonly AtomicInteger algoCounter = new AtomicInteger(0);
        public string NumberOfThreadsDisplay => NumberOfThreads == 0 ? "-" : NumberOfThreads.ToString();

        public AlgoRecord(string Method, float TimeInMilliseconds, int NumberOfThreads) : this(algoCounter.IncrementAndGet(), Method, TimeInMilliseconds , NumberOfThreads) { }

    }
}