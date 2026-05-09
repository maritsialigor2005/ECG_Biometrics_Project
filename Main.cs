using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DSP_Project
{
    class MainProgram
    {
        public static void Run(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("ECG Biometrics System");
            Console.WriteLine("==========================================");
            Console.WriteLine("");

            // ============================================
            // STEP 1: PREPROCESSING
            // ============================================
            Console.WriteLine("STEP 1: Preprocessing");
            Console.WriteLine("------------------------------------------");

            PreProcessing pre = new PreProcessing();

            string[] files = {
                @"..\..\..\Dataset\person1.csv",
                @"..\..\..\Dataset\person2.csv",
                @"..\..\..\Dataset\person3.csv",
                @"..\..\..\Dataset\person4.csv"
            };

            List<double[]> allSegments = new List<double[]>();
            List<int> personIds = new List<int>();
            int[] segmentCounts = new int[4];

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine("Processing Person " + (i + 1) + "...");
                List<double[]> segments = pre.Run(files[i]);

                segmentCounts[i] = segments.Count;

                for (int j = 0; j < segments.Count; j++)
                {
                    allSegments.Add(segments[j]);
                    personIds.Add(i);
                }
                Console.WriteLine("  -> " + segments.Count + " segments");
                Console.WriteLine("");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Preprocessing Summary:");
            Console.WriteLine("  Person 1: " + segmentCounts[0] + " segments");
            Console.WriteLine("  Person 2: " + segmentCounts[1] + " segments");
            Console.WriteLine("  Person 3: " + segmentCounts[2] + " segments");
            Console.WriteLine("  Person 4: " + segmentCounts[3] + " segments");
            Console.WriteLine("  Total: " + allSegments.Count + " segments");
            Console.WriteLine("==========================================");
            Console.WriteLine("");

            // ============================================
            // STEP 2: FEATURE EXTRACTION
            // ============================================
            Console.WriteLine("STEP 2: Feature Extraction");
            Console.WriteLine("------------------------------------------");

            Autocorrelation ac = new Autocorrelation();
            DctProcessor dct = new DctProcessor();

            List<double[]> allFeatures = new List<double[]>();
            List<int> allLabels = new List<int>();

            for (int i = 0; i < allSegments.Count; i++)
            {
                double[] corr = ac.Execute(allSegments[i]);
                double[] features = dct.Execute(corr);

                double[] trimmed = new double[20];
                for (int j = 0; j < 20 && j < features.Length; j++)
                {
                    trimmed[j] = features[j];
                }

                allFeatures.Add(trimmed);
                allLabels.Add(personIds[i]);
            }

            Console.WriteLine("Feature extraction complete!");
            Console.WriteLine("  Total feature vectors: " + allFeatures.Count);
            Console.WriteLine("  Each vector has 20 coefficients");
            Console.WriteLine("");
            Console.WriteLine("Feature Summary:");
            Console.WriteLine("  Person 1: " + segmentCounts[0] + " vectors");
            Console.WriteLine("  Person 2: " + segmentCounts[1] + " vectors");
            Console.WriteLine("  Person 3: " + segmentCounts[2] + " vectors");
            Console.WriteLine("  Person 4: " + segmentCounts[3] + " vectors");
            Console.WriteLine("==========================================");
            Console.WriteLine("");

            // ============================================
            // STEP 3: CLASSIFICATION
            // ============================================
            Console.WriteLine("STEP 3: Classification");
            Console.WriteLine("------------------------------------------");

            double[][] featuresArray = new double[allFeatures.Count][];
            int[] labelsArray = new int[allLabels.Count];

            for (int i = 0; i < allFeatures.Count; i++)
            {
                featuresArray[i] = allFeatures[i];
                labelsArray[i] = allLabels[i];
            }

            // Shuffle the data
            Random rand = new Random(42);
            List<int> indexes = new List<int>();
            for (int i = 0; i < featuresArray.Length; i++)
            {
                indexes.Add(i);
            }

            for (int i = 0; i < indexes.Count; i++)
            {
                int r = rand.Next(i, indexes.Count);
                int temp = indexes[i];
                indexes[i] = indexes[r];
                indexes[r] = temp;
            }

            int trainSize = (int)(featuresArray.Length * 0.7);

            List<double[]> trainX = new List<double[]>();
            List<int> trainY = new List<int>();
            List<double[]> testX = new List<double[]>();
            List<int> testY = new List<int>();

            for (int i = 0; i < indexes.Count; i++)
            {
                int idx = indexes[i];
                if (i < trainSize)
                {
                    trainX.Add(featuresArray[idx]);
                    trainY.Add(labelsArray[idx]);
                }
                else
                {
                    testX.Add(featuresArray[idx]);
                    testY.Add(labelsArray[idx]);
                }
            }

            double[][] trainFeatures = trainX.ToArray();
            int[] trainLabels = trainY.ToArray();
            double[][] testFeatures = testX.ToArray();
            int[] testLabels = testY.ToArray();

            Console.WriteLine("Data Split:");
            Console.WriteLine("  Training samples: " + trainFeatures.Length);
            Console.WriteLine("  Testing samples: " + testFeatures.Length);
            Console.WriteLine("");

            // KNN Classification
            Console.WriteLine("Running KNN Classifier...");
            int[] knnPred = new int[testFeatures.Length];
            for (int i = 0; i < testFeatures.Length; i++)
            {
                knnPred[i] = ECGClassifier.PredictKNN(trainFeatures, trainLabels, testFeatures[i]);
            }
            double knnAccuracy = ECGClassifier.CalculateAccuracy(testLabels, knnPred);

            // SVM Classification
            Console.WriteLine("Running SVM Classifier...");
            int[] svmPred = new int[testFeatures.Length];
            for (int i = 0; i < testFeatures.Length; i++)
            {
                svmPred[i] = ECGClassifier.PredictSVM(trainFeatures, trainLabels, testFeatures[i]);
            }
            double svmAccuracy = ECGClassifier.CalculateAccuracy(testLabels, svmPred);

            // Random Forest Classification
            Console.WriteLine("Running Random Forest Classifier...");
            int[] rfPred = new int[testFeatures.Length];
            for (int i = 0; i < testFeatures.Length; i++)
            {
                rfPred[i] = ECGClassifier.PredictRandomForest(trainFeatures, trainLabels, testFeatures[i]);
            }
            double rfAccuracy = ECGClassifier.CalculateAccuracy(testLabels, rfPred);

            // ============================================
            // BUILD CONFUSION MATRIX
            // ============================================
            int[,] confusion = new int[4, 4];

            for (int i = 0; i < testLabels.Length; i++)
            {
                int actual = testLabels[i];
                int predicted = knnPred[i];
                confusion[actual, predicted]++;
            }

            // ============================================
            // PRINT RESULTS WITH CONFUSION MATRIX
            // ============================================
            Console.WriteLine("");
            Console.WriteLine("==========================================");
            Console.WriteLine("CLASSIFICATION RESULTS");
            Console.WriteLine("==========================================");
            Console.WriteLine("");

            Console.WriteLine("Accuracy:");
            Console.WriteLine("  KNN: ............ " + knnAccuracy.ToString("F1") + "%");
            Console.WriteLine("  SVM: ............ " + svmAccuracy.ToString("F1") + "%");
            Console.WriteLine("  Random Forest: .. " + rfAccuracy.ToString("F1") + "%");
            Console.WriteLine("");

            // Print Confusion Matrix
            Console.WriteLine("==========================================");
            Console.WriteLine("CONFUSION MATRIX (KNN)");
            Console.WriteLine("==========================================");
            Console.WriteLine("");
            Console.WriteLine("              Predicted Class");
            Console.WriteLine("              P1    P2    P3    P4");
            Console.WriteLine("              --------------------");
            Console.WriteLine("Actual  P1    " + confusion[0, 0].ToString().PadLeft(2) + "    " + confusion[0, 1].ToString().PadLeft(2) + "    " + confusion[0, 2].ToString().PadLeft(2) + "    " + confusion[0, 3].ToString().PadLeft(2));
            Console.WriteLine("        P2    " + confusion[1, 0].ToString().PadLeft(2) + "    " + confusion[1, 1].ToString().PadLeft(2) + "    " + confusion[1, 2].ToString().PadLeft(2) + "    " + confusion[1, 3].ToString().PadLeft(2));
            Console.WriteLine("        P3    " + confusion[2, 0].ToString().PadLeft(2) + "    " + confusion[2, 1].ToString().PadLeft(2) + "    " + confusion[2, 2].ToString().PadLeft(2) + "    " + confusion[2, 3].ToString().PadLeft(2));
            Console.WriteLine("        P4    " + confusion[3, 0].ToString().PadLeft(2) + "    " + confusion[3, 1].ToString().PadLeft(2) + "    " + confusion[3, 2].ToString().PadLeft(2) + "    " + confusion[3, 3].ToString().PadLeft(2));
            Console.WriteLine("");

            // Per-Class Accuracy
            Console.WriteLine("==========================================");
            Console.WriteLine("PER-CLASS ACCURACY (KNN)");
            Console.WriteLine("==========================================");
            Console.WriteLine("");

            for (int i = 0; i < 4; i++)
            {
                int total = confusion[i, 0] + confusion[i, 1] + confusion[i, 2] + confusion[i, 3];
                int correct = confusion[i, i];
                double classAcc = (double)correct / total * 100;
                Console.WriteLine("  Person " + (i + 1) + ": " + classAcc.ToString("F1") + "% (" + correct + "/" + total + " correct)");
            }

            Console.WriteLine("");
            Console.WriteLine("==========================================");
            Console.WriteLine("BEST ACCURACY: " + knnAccuracy.ToString("F1") + "% (KNN)");
            Console.WriteLine("==========================================");
            Console.WriteLine("");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}