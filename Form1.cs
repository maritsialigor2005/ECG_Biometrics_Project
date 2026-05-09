using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DSP_Project
{
    public class Form1 : Form
    {
        private TextBox outputBox;
        private Label resultLabel;
        private PictureBox chartBox;

        private List<double[]> allSegments;
        private List<int> personIds;
        private List<double[]> allFeatures;
        private List<int> allLabels;

        private double knnAccuracy, svmAccuracy, rfAccuracy;

        public Form1()
        {
            this.Text = "ECG Biometrics System";
            this.Size = new Size(950, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            CreateControls();
        }

        private void CreateControls()
        {
            // Title
            Label title = new Label();
            title.Text = "ECG Biometrics System";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Size = new Size(400, 40);
            title.Location = new Point(250, 15);
            this.Controls.Add(title);

            // Buttons
            Button btnLoad = new Button();
            btnLoad.Text = "1. Load Data";
            btnLoad.Size = new Size(140, 40);
            btnLoad.Location = new Point(50, 70);
            btnLoad.BackColor = Color.LightBlue;
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);

            Button btnPre = new Button();
            btnPre.Text = "2. Preprocess";
            btnPre.Size = new Size(140, 40);
            btnPre.Location = new Point(210, 70);
            btnPre.BackColor = Color.LightGreen;
            btnPre.Click += BtnPre_Click;
            this.Controls.Add(btnPre);

            Button btnFeat = new Button();
            btnFeat.Text = "3. Features";
            btnFeat.Size = new Size(140, 40);
            btnFeat.Location = new Point(370, 70);
            btnFeat.BackColor = Color.LightYellow;
            btnFeat.Click += BtnFeat_Click;
            this.Controls.Add(btnFeat);

            Button btnClass = new Button();
            btnClass.Text = "4. Classify";
            btnClass.Size = new Size(140, 40);
            btnClass.Location = new Point(530, 70);
            btnClass.BackColor = Color.LightCoral;
            btnClass.Click += BtnClass_Click;
            this.Controls.Add(btnClass);

            Button btnRun = new Button();
            btnRun.Text = "RUN ALL";
            btnRun.Size = new Size(140, 40);
            btnRun.Location = new Point(690, 70);
            btnRun.BackColor = Color.Gold;
            btnRun.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRun.Click += BtnRun_Click;
            this.Controls.Add(btnRun);

            // Output box
            outputBox = new TextBox();
            outputBox.Location = new Point(50, 130);
            outputBox.Size = new Size(830, 320);
            outputBox.Multiline = true;
            outputBox.ScrollBars = ScrollBars.Vertical;
            outputBox.ReadOnly = true;
            outputBox.Font = new Font("Consolas", 9);
            outputBox.BackColor = Color.Black;
            outputBox.ForeColor = Color.LightGreen;
            this.Controls.Add(outputBox);

            // Result label
            resultLabel = new Label();
            resultLabel.Text = "Click RUN ALL to start";
            resultLabel.Size = new Size(800, 40);
            resultLabel.Location = new Point(50, 470);
            resultLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            this.Controls.Add(resultLabel);

            // Chart title
            Label chartTitle = new Label();
            chartTitle.Text = "ECG Signal (first segment):";
            chartTitle.Location = new Point(50, 520);
            chartTitle.Size = new Size(180, 25);
            this.Controls.Add(chartTitle);

            // Chart box
            chartBox = new PictureBox();
            chartBox.Location = new Point(50, 550);
            chartBox.Size = new Size(830, 140);
            chartBox.BackColor = Color.White;
            chartBox.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(chartBox);
        }

        private void Log(string msg)
        {
            if (outputBox != null)
            {
                outputBox.AppendText(msg + Environment.NewLine);
                outputBox.ScrollToCaret();
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            Log("> Loading data...");
            string path = @"..\..\..\Dataset";
            if (!Directory.Exists(path) || !File.Exists(path + "\\person1.csv"))
            {
                Log("No data found. Generating sample data...");
                SampleDataGenerator.GenerateSampleECGData();
            }
            Log("Data ready");
            Log("");
        }

        private void BtnPre_Click(object sender, EventArgs e)
        {
            Log("> Running preprocessing...");
            PreProcessing pre = new PreProcessing();
            allSegments = new List<double[]>();
            personIds = new List<int>();

            string[] files = {
                @"..\..\..\Dataset\person1.csv",
                @"..\..\..\Dataset\person2.csv",
                @"..\..\..\Dataset\person3.csv",
                @"..\..\..\Dataset\person4.csv"
            };

            for (int i = 0; i < files.Length; i++)
            {
                Log("Person " + (i + 1) + ":");
                List<double[]> segs = pre.Run(files[i]);
                for (int j = 0; j < segs.Count; j++)
                {
                    allSegments.Add(segs[j]);
                    personIds.Add(i);
                }
                Log("  -> " + segs.Count + " segments");
            }
            Log("Total: " + allSegments.Count + " segments");
            Log("");

            if (allSegments.Count > 0)
            {
                DrawSignal(allSegments[0]);
            }
        }

        private void DrawSignal(double[] signal)
        {
            if (chartBox == null) return;

            Bitmap bmp = new Bitmap(chartBox.Width, chartBox.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            int w = chartBox.Width;
            int h = chartBox.Height;
            int len = Math.Min(signal.Length, w);

            if (len < 2) return;

            double max = signal[0];
            double min = signal[0];
            for (int i = 0; i < len; i++)
            {
                if (signal[i] > max) max = signal[i];
                if (signal[i] < min) min = signal[i];
            }

            double range = max - min;
            if (range < 0.001) range = 1;

            Pen pen = new Pen(Color.Blue, 1);

            for (int i = 0; i < len - 1; i++)
            {
                float x1 = i;
                float x2 = i + 1;
                float y1 = h - (float)((signal[i] - min) / range * (h - 40) + 20);
                float y2 = h - (float)((signal[i + 1] - min) / range * (h - 40) + 20);

                g.DrawLine(pen, x1, y1, x2, y2);
            }

            chartBox.Image = bmp;
        }

        private void BtnFeat_Click(object sender, EventArgs e)
        {
            Log("> Extracting features...");

            if (allSegments == null || allSegments.Count == 0)
            {
                Log("ERROR: Run preprocessing first!");
                return;
            }

            Autocorrelation ac = new Autocorrelation();
            DctProcessor dct = new DctProcessor();
            allFeatures = new List<double[]>();
            allLabels = new List<int>();

            for (int i = 0; i < allSegments.Count; i++)
            {
                double[] corr = ac.Execute(allSegments[i]);
                double[] features = dct.Execute(corr);
                double[] trimmed = new double[20];
                for (int j = 0; j < 20; j++)
                {
                    trimmed[j] = features[j];
                }
                allFeatures.Add(trimmed);
                allLabels.Add(personIds[i]);
            }

            Log("Extracted " + allFeatures.Count + " feature vectors");
            Log("");
        }

        private void BtnClass_Click(object sender, EventArgs e)
        {
            Log("> Running classification...");

            if (allFeatures == null || allFeatures.Count == 0)
            {
                Log("ERROR: Run feature extraction first!");
                return;
            }

            double[][] features = new double[allFeatures.Count][];
            int[] labels = new int[allLabels.Count];
            for (int i = 0; i < allFeatures.Count; i++)
            {
                features[i] = allFeatures[i];
                labels[i] = allLabels[i];
            }

            Random rand = new Random(42);
            List<int> idx = new List<int>();
            for (int i = 0; i < features.Length; i++) idx.Add(i);

            for (int i = 0; i < idx.Count; i++)
            {
                int r = rand.Next(i, idx.Count);
                int temp = idx[i];
                idx[i] = idx[r];
                idx[r] = temp;
            }

            int trainSize = (int)(features.Length * 0.7);

            List<double[]> trainX = new List<double[]>();
            List<int> trainY = new List<int>();
            List<double[]> testX = new List<double[]>();
            List<int> testY = new List<int>();

            for (int i = 0; i < idx.Count; i++)
            {
                int ix = idx[i];
                if (i < trainSize)
                {
                    trainX.Add(features[ix]);
                    trainY.Add(labels[ix]);
                }
                else
                {
                    testX.Add(features[ix]);
                    testY.Add(labels[ix]);
                }
            }

            double[][] trF = trainX.ToArray();
            int[] trL = trainY.ToArray();
            double[][] teF = testX.ToArray();
            int[] teL = testY.ToArray();

            Log("Training samples: " + trF.Length);
            Log("Testing samples: " + teF.Length);
            Log("");

            // KNN
            int[] knnPred = new int[teF.Length];
            for (int i = 0; i < teF.Length; i++)
            {
                knnPred[i] = ECGClassifier.PredictKNN(trF, trL, teF[i]);
            }
            knnAccuracy = ECGClassifier.CalculateAccuracy(teL, knnPred);

            // SVM
            int[] svmPred = new int[teF.Length];
            for (int i = 0; i < teF.Length; i++)
            {
                svmPred[i] = ECGClassifier.PredictSVM(trF, trL, teF[i]);
            }
            svmAccuracy = ECGClassifier.CalculateAccuracy(teL, svmPred);

            // Random Forest
            int[] rfPred = new int[teF.Length];
            for (int i = 0; i < teF.Length; i++)
            {
                rfPred[i] = ECGClassifier.PredictRandomForest(trF, trL, teF[i]);
            }
            rfAccuracy = ECGClassifier.CalculateAccuracy(teL, rfPred);

            Log("");
            Log("=== RESULTS ===");
            Log("KNN: " + knnAccuracy + "%");
            Log("SVM: " + svmAccuracy + "%");
            Log("Random Forest: " + rfAccuracy + "%");
            Log("");

            resultLabel.Text = "KNN: " + knnAccuracy + "%   |   SVM: " + svmAccuracy + "%   |   RF: " + rfAccuracy + "%";

            if (knnAccuracy == 100)
            {
                resultLabel.ForeColor = Color.Green;
            }
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            Log("========================================");
            Log("RUNNING COMPLETE PIPELINE");
            Log("========================================");
            Log("");

            BtnLoad_Click(sender, e);
            BtnPre_Click(sender, e);
            BtnFeat_Click(sender, e);
            BtnClass_Click(sender, e);

            Log("");
            Log("========================================");
            Log("PIPELINE COMPLETE!");
            Log("========================================");
        }
    }
}