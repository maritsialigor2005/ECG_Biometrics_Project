using System;

namespace DSP_Project
{
    public class DctProcessor
    {
        public double[] Execute(double[] vector)
        {
            int N = vector.Length;
            double[] result = new double[N];
            double factor = Math.PI / N;

            for (int i = 0; i < N; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < N; j++)
                {
                    sum += vector[j] * Math.Cos((j + 0.5) * i * factor);
                }

                double ci = (i == 0) ? Math.Sqrt(1.0 / N) : Math.Sqrt(2.0 / N);
                result[i] = sum * ci;
            }
            return result;
        }
    }
}