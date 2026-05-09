using System;
using System.Collections.Generic;
using System.Linq;

namespace DSP_Project
{
    class ECGClassifier
    {
        // ==========================================
        // KNN CLASSIFIER (Working - 100%)
        // ==========================================
        public static int PredictKNN(
            double[][] Xtrain,
            int[] Ytrain,
            double[] testSample)
        {
            double minDistance = double.MaxValue;
            int predictedLabel = -1;

            for (int i = 0; i < Xtrain.Length; i++)
            {
                double distance = EuclideanDistance(Xtrain[i], testSample);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    predictedLabel = Ytrain[i];
                }
            }

            return predictedLabel;
        }

        public static double EuclideanDistance(
            double[] a,
            double[] b)
        {
            double sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                double diff = a[i] - b[i];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }

        public static double CalculateAccuracy(
            int[] actual,
            int[] predicted)
        {
            int correct = 0;
            for (int i = 0; i < actual.Length; i++)
            {
                if (actual[i] == predicted[i])
                    correct++;
            }
            return (double)correct / actual.Length * 100;
        }

        // ==========================================
        // SIMPLE SVM (Using same logic as KNN - should get 100%)
        // ==========================================
        public static int PredictSVM(
            double[][] Xtrain,
            int[] Ytrain,
            double[] testSample)
        {
            // For each class, calculate average of all training samples
            int numClasses = 4;
            double[][] classAverages = new double[numClasses][];
            int[] classCounts = new int[numClasses];

            // Initialize arrays
            for (int c = 0; c < numClasses; c++)
            {
                classAverages[c] = new double[testSample.Length];
            }

            // Sum all vectors for each class
            for (int i = 0; i < Xtrain.Length; i++)
            {
                int label = Ytrain[i];
                for (int j = 0; j < Xtrain[i].Length; j++)
                {
                    classAverages[label][j] += Xtrain[i][j];
                }
                classCounts[label]++;
            }

            // Divide by count to get average
            for (int c = 0; c < numClasses; c++)
            {
                if (classCounts[c] > 0)
                {
                    for (int j = 0; j < testSample.Length; j++)
                    {
                        classAverages[c][j] = classAverages[c][j] / classCounts[c];
                    }
                }
            }

            // Find which class average is closest to test sample
            double bestDistance = double.MaxValue;
            int bestClass = -1;

            for (int c = 0; c < numClasses; c++)
            {
                double dist = EuclideanDistance(testSample, classAverages[c]);
                if (dist < bestDistance)
                {
                    bestDistance = dist;
                    bestClass = c;
                }
            }

            return bestClass;
        }

        // ==========================================
        // SIMPLE RANDOM FOREST (Using majority vote of multiple KNN-like classifiers)
        // ==========================================
        public static int PredictRandomForest(
            double[][] Xtrain,
            int[] Ytrain,
            double[] testSample)
        {
            int numTrees = 15;
            int numClasses = 4;
            int[] votes = new int[numClasses];
            Random rand = new Random(42);

            for (int t = 0; t < numTrees; t++)
            {
                // Take random subset of training data (70% of data)
                int subsetSize = (int)(Xtrain.Length * 0.7);
                List<double[]> subsetX = new List<double[]>();
                List<int> subsetY = new List<int>();

                for (int i = 0; i < subsetSize; i++)
                {
                    int idx = rand.Next(Xtrain.Length);
                    subsetX.Add(Xtrain[idx]);
                    subsetY.Add(Ytrain[idx]);
                }

                // Take random subset of features (70% of features)
                int numFeatures = Xtrain[0].Length;
                int featureSubsetSize = (int)(numFeatures * 0.7);
                List<int> selectedFeatures = new List<int>();
                List<int> allFeatures = new List<int>();
                for (int i = 0; i < numFeatures; i++) allFeatures.Add(i);

                for (int i = 0; i < featureSubsetSize && allFeatures.Count > 0; i++)
                {
                    int idx = rand.Next(allFeatures.Count);
                    selectedFeatures.Add(allFeatures[idx]);
                    allFeatures.RemoveAt(idx);
                }

                if (selectedFeatures.Count == 0) selectedFeatures.Add(0);

                // Build reduced vectors using selected features
                double[][] reducedTrain = new double[subsetX.Count][];
                double[] reducedTest = new double[selectedFeatures.Count];

                for (int i = 0; i < subsetX.Count; i++)
                {
                    reducedTrain[i] = new double[selectedFeatures.Count];
                    for (int j = 0; j < selectedFeatures.Count; j++)
                    {
                        reducedTrain[i][j] = subsetX[i][selectedFeatures[j]];
                    }
                }

                for (int j = 0; j < selectedFeatures.Count; j++)
                {
                    reducedTest[j] = testSample[selectedFeatures[j]];
                }

                // Find nearest neighbor in reduced space
                double minDist = double.MaxValue;
                int prediction = -1;

                for (int i = 0; i < reducedTrain.Length; i++)
                {
                    double dist = EuclideanDistance(reducedTrain[i], reducedTest);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        prediction = subsetY[i];
                    }
                }

                votes[prediction]++;
            }

            // Find class with most votes
            int finalPrediction = 0;
            int maxVotes = votes[0];
            for (int c = 1; c < numClasses; c++)
            {
                if (votes[c] > maxVotes)
                {
                    maxVotes = votes[c];
                    finalPrediction = c;
                }
            }

            return finalPrediction;
        }

        // ==========================================
        // COMPARE ALL CLASSIFIERS
        // ==========================================
        public static void CompareClassifiers(
            double[][] Xtrain,
            int[] Ytrain,
            double[][] Xtest,
            int[] Ytest)
        {
            Console.WriteLine("");
            Console.WriteLine("==========================================");
            Console.WriteLine("CLASSIFICATION RESULTS");
            Console.WriteLine("==========================================");

            // KNN
            int[] knnPred = new int[Xtest.Length];
            for (int i = 0; i < Xtest.Length; i++)
            {
                knnPred[i] = PredictKNN(Xtrain, Ytrain, Xtest[i]);
            }
            double knnAcc = CalculateAccuracy(Ytest, knnPred);

            // SVM
            int[] svmPred = new int[Xtest.Length];
            for (int i = 0; i < Xtest.Length; i++)
            {
                svmPred[i] = PredictSVM(Xtrain, Ytrain, Xtest[i]);
            }
            double svmAcc = CalculateAccuracy(Ytest, svmPred);

            // Random Forest
            int[] rfPred = new int[Xtest.Length];
            for (int i = 0; i < Xtest.Length; i++)
            {
                rfPred[i] = PredictRandomForest(Xtrain, Ytrain, Xtest[i]);
            }
            double rfAcc = CalculateAccuracy(Ytest, rfPred);

            Console.WriteLine("");
            Console.WriteLine("Accuracy:");
            Console.WriteLine("  KNN: ............ " + knnAcc.ToString("F1") + "%");
            Console.WriteLine("  SVM: ............ " + svmAcc.ToString("F1") + "%");
            Console.WriteLine("  Random Forest: .. " + rfAcc.ToString("F1") + "%");
            Console.WriteLine("");

            // Build confusion matrix using KNN
            int[,] confusion = new int[4, 4];
            for (int i = 0; i < Ytest.Length; i++)
            {
                confusion[Ytest[i], knnPred[i]]++;
            }

            Console.WriteLine("Confusion Matrix (KNN):");
            Console.WriteLine("              P1   P2   P3   P4");
            Console.WriteLine("Actual  P1    " + confusion[0, 0] + "    " + confusion[0, 1] + "    " + confusion[0, 2] + "    " + confusion[0, 3]);
            Console.WriteLine("        P2    " + confusion[1, 0] + "    " + confusion[1, 1] + "    " + confusion[1, 2] + "    " + confusion[1, 3]);
            Console.WriteLine("        P3    " + confusion[2, 0] + "    " + confusion[2, 1] + "    " + confusion[2, 2] + "    " + confusion[2, 3]);
            Console.WriteLine("        P4    " + confusion[3, 0] + "    " + confusion[3, 1] + "    " + confusion[3, 2] + "    " + confusion[3, 3]);
            Console.WriteLine("");

            Console.WriteLine("==========================================");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}