using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media;

namespace SHA512HashWpf.Hash
{
    internal class HashContext
    {
        private HashStrategy _hashStrategy = new HashCsharp(); // defaultowo ustawiona strategia na HashCsharp

        public void setStrategy(HashStrategy hashStrategy)
        {
            if (hashStrategy != null)
            {
                _hashStrategy = hashStrategy;
            }
        }

        public HashResult Hash(string input, int numberOfThreads)
        {
            string[] inputs = input.Split(' ');
            byte[][] inputsAsBytes = new byte[inputs.Length][];
            
            for (int i = 0; i < inputs.Length; i++)
            {
                inputsAsBytes[i] = Encoding.UTF8.GetBytes(inputs[i]);
            }

            string[] outputs = new string[inputs.Length]; // tworze tablice o rozmiarze liczby inputów, aby przechowywać wyniki haszowania

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Tutaj zaczynamy parallel;
            Parallel.For(0, inputsAsBytes.Length,
            new ParallelOptions { MaxDegreeOfParallelism = numberOfThreads },
            i =>
            {
                outputs[i] = inputs[i] + " ---> " + Convert.ToHexString(_hashStrategy.Hash(inputsAsBytes[i]));

            });
            // Koniec parallel;

            stopwatch.Stop();

            float elapsedTime = (float)stopwatch.Elapsed.TotalMilliseconds; // czas w milisekundach

            string outputAsString = string.Join("\n", outputs);

            return new HashResult(outputAsString, elapsedTime);
        }

        public string getMethod()
        {
            if (_hashStrategy is HashCsharp)
            {
                return "C#";
            }
            else if (_hashStrategy is HashAsm)
            {
                return "ASM DLL";
            }
            else
            {
                return "Unknown";
            }
        }
    }
}
