using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using NWaves.Signals;
using NWaves.Filters.Butterworth;

namespace DSP_Project
{
    class PreProcessing
    {
        public List<double[]> Run(string path)
        {
            Console.WriteLine("Pre processing Started for file: " + path);

            // 1. Load the Data (No header in your dataset)
            double[] rawSignal = readCSV(path);
            Console.WriteLine("Loaded " + rawSignal.Length + " samples from " + path);

            // 2. Remove Mean
            double[] centeredSignal = removeMean(rawSignal);
            Console.WriteLine("Mean removed.");

            // 3. Apply Bandpass Filter (1 to 40 Hz)
            double[] filteredSignal = applyBandpassFilter(centeredSignal, 1000);
            Console.WriteLine("Bandpass filter (Butterworth 1 to 40 HZ) applied.");

            // 4. Normalize
            double[] normalizedSignal = normalizeSignal(filteredSignal);
            Console.WriteLine("Signal normalized (Min-Max scaled).");

            // 5. Downsample (Reducing 1000Hz to 250Hz means a factor of 4)
            double[] downsampledSignal = downsample(normalizedSignal, 4);
            Console.WriteLine("Resampled by factor of 4. New FS = 250Hz. New Length: " + downsampledSignal.Length);

            // 6. Detect Peaks (Passing 250 as the new sampling rate)
            int[] peaks = detectPeaks(downsampledSignal, 250);
            Console.WriteLine("Detected " + peaks.Length + " R-peaks.");

            // 7. Segment Beats (Chunks of 4)
            List<double[]> segmentedData = segmentBeats(downsampledSignal, peaks);
            Console.WriteLine("Segmented into " + segmentedData.Count + " chunks of 4 heartbeats.");

            save(segmentedData, path);

            Console.WriteLine("\nPreprocessing complete! Ready for feature extraction.");
            return segmentedData;
        }

        static double[] readCSV(string path)
        {
            return File.ReadAllLines(path)
                       .Select(double.Parse)
                       .ToArray();
        }

        static double[] removeMean(double[] signal)
        {
            double mean = signal.Average();
            return signal.Select(val => val - mean).ToArray();
        }

        static double[] applyBandpassFilter(double[] signal, int samplingRate)
        {
            float[] floatSignal = signal.Select(x => (float)x).ToArray();
            var discreteSignal = new DiscreteSignal(samplingRate, floatSignal);

            var filter = new BandPassFilter(1.0 / samplingRate, 40.0 / samplingRate, 2);

            var filtered = filter.ApplyTo(discreteSignal);
            return filtered.Samples.Select(x => (double)x).ToArray();
        }

        static double[] normalizeSignal(double[] signal)
        {
            double min = signal.Min();
            double max = signal.Max();
            double range = max - min;

            if (range == 0)
            {
                return signal;
            }

            return signal.Select(val => (val - min) / range).ToArray();
        }

        static double[] downsample(double[] signal, int factor)
        {
            return signal.Where((x, i) => i % factor == 0).ToArray();
        }

        static int[] detectPeaks(double[] signal, int fs)
        {
            var peaks = new List<int>();

            double trueMax = 0;
            for (int i = fs; i < signal.Length; i++)
            {
                if (signal[i] > trueMax)
                {
                    trueMax = signal[i];
                }
            }

            double threshold = trueMax * 0.5;

            for (int i = fs; i < signal.Length - fs; i++)
            {
                if (signal[i] > threshold &&
                    signal[i] > signal[i - 1] &&
                    signal[i] > signal[i + 1])
                {
                    peaks.Add(i);
                    i += (int)(fs * 0.4);
                }
            }

            return peaks.ToArray();
        }

        static List<double[]> segmentBeats(double[] signal, int[] peaks)
        {
            var segments = new List<double[]>();

            for (int i = 0; i < peaks.Length - 4; i++)
            {
                int start = peaks[i];
                int end = peaks[i + 4];

                double[] seg = new double[end - start];
                Array.Copy(signal, start, seg, 0, seg.Length);

                segments.Add(seg);
            }

            return segments;
        }

        static void save(List<double[]> segments, string name)
        {
            string fileName = Path.GetFileName(name);
            Directory.CreateDirectory(@"..\..\..\CleanData");
            string filePath = Path.Combine(@"..\..\..\CleanData", fileName);

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (double[] segment in segments)
                {
                    string row = string.Join(",", segment);
                    sw.WriteLine(row);
                }
            }

            Console.WriteLine($"Saved {segments.Count} segments to {filePath}");
        }
    }
}