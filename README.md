# ECG_Biometrics_Project
ECG-Based Biometrics Identification System using Digital Signal Processing (DSP) techniques. The project applies preprocessing, autocorrelation, DCT feature extraction, and machine learning classifiers to distinguish between individuals using ECG signals from the PTB dataset.

Overview
This project implements an ECG-based biometric recognition system using Digital Signal Processing (DSP) and Machine Learning techniques.
The system identifies individuals based on their unique ECG (Electrocardiogram) signals using preprocessing, feature extraction, and classification algorithms.
The project was developed in C# using the PTB ECG dataset.

Features


ECG signal preprocessing


Mean removal


Butterworth Bandpass Filter (1–40 Hz)


Signal normalization


Downsampling / resampling


Heartbeat segmentation


Autocorrelation feature extraction


Discrete Cosine Transform (DCT)


Machine Learning classification


K-Nearest Neighbors (KNN) classifier



Dataset
The project uses the PTB Diagnostic ECG Database with a sampling rate of 1000 Hz.

Preprocessing Pipeline


Mean Removal


Butterworth Bandpass Filtering (1–40 Hz)


Signal Normalization


Downsampling to reduce computation


ECG Segmentation into windows containing approximately 4 heartbeats



Feature Extraction
The following DSP techniques were applied:


Autocorrelation (AC) to extract significant coefficients


Discrete Cosine Transform (DCT) to obtain compact frequency-domain features



Classification
Different machine learning classifiers were tested, including:


K-Nearest Neighbors (KNN)


The system classifies ECG signals into their corresponding individual labels.

Technologies Used


C#


.NET


DSP Techniques


NWaves Library


Machine Learning Algorithms



Project Structure
├── PreProcessing.cs├── FeatureExtraction.cs├── Classification.cs├── CleanData/├── Dataset/└── README.md

How to Run


Clone the repository


Open the solution in Visual Studio 2022


Install required NuGet packages


Build and run the project



Results
The project successfully preprocesses ECG signals, extracts meaningful features, and classifies individuals based on their ECG patterns.

Contributors
Developed as part of a Digital Signal Processing (DSP) practical project.
