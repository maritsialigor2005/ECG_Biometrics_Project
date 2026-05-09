using System;
using System.IO;
using System.Linq;

namespace DSP_Project
{
    public class SampleDataGenerator
    {
        public static void GenerateSampleECGData()
        {
            string dataPath = @"..\..\..\Dataset";
            System.IO.Directory.CreateDirectory(dataPath);

            Random rnd = new Random(42);
            int fs = 1000;
            int duration = 30;
            int total = fs * duration;

            double[][] allData = new double[4][];

            double[] heartRates = { 1.2, 1.0, 1.4, 0.9 };

            for (int p = 0; p < 4; p++)
            {
                double[] signal = new double[total];

                for (int i = 0; i < total; i++)
                {
                    double t = i / (double)fs;
                    signal[i] += Math.Sin(2 * Math.PI * heartRates[p] * t);
                    signal[i] += 0.3 * Math.Sin(4 * Math.PI * heartRates[p] * t);
                    signal[i] += 0.15 * Math.Sin(6 * Math.PI * heartRates[p] * t);
                    signal[i] += (rnd.NextDouble() - 0.5) * 0.1;
                }

                double max = signal.Max();
                double min = signal.Min();
                for (int i = 0; i < signal.Length; i++)
                {
                    signal[i] = (signal[i] - min) / (max - min);
                }

                allData[p] = signal;
            }

            for (int p = 0; p < 4; p++)
            {
                string file = dataPath + "\\person" + (p + 1) + ".csv";
                using (StreamWriter sw = new StreamWriter(file))
                {
                    for (int i = 0; i < allData[p].Length; i++)
                    {
                        sw.WriteLine(allData[p][i]);
                    }
                }
            }

            Console.WriteLine("Sample data created");
        }
    }
}