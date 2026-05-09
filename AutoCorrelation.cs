using System;

namespace DSP_Project
{
    public class Autocorrelation
    {
        public double[] Execute(double[] signal)
        {
            int N = signal.Length;
            double[] result = new double[N];

            for (int l = 0; l < N; l++)
            {
                double sum = 0;
                for (int n = 0; n < N - l; n++)
                {
                    sum += signal[n] * signal[n + l];
                }
                result[l] = sum / N;
            }
            return result;
        }
    }
}