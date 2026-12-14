# 🤖 Machine Learning Labs — AI-3202 (Practical)

**Muhammad Haris Hassan** · Roll No **24F-AI-130** · BS Artificial Intelligence (Batch 2024)
Dawood University of Engineering & Technology (DUET), Karachi · Instructor: **Engr. Hamza Farooqui**

All 14 labs of the *Machine Learning (Practical) Manual — Batch 2024*, as Google-Colab-ready Jupyter notebooks **with outputs saved**.
Click a badge to open a lab in Colab and run it top-to-bottom (datasets load automatically from scikit-learn or public URLs).

📘 **Completed lab manual** with code + output screenshots for every lab: [`docs/ML-Lab-Manual-2024Batch-Completed-24F-AI-130.pdf`](docs/ML-Lab-Manual-2024Batch-Completed-24F-AI-130.pdf) (Word version in the same folder).

---

## 📚 Lab index

| # | Lab | Dataset | Key result | Notebook |
|---|---|---|---|---|
| 01 | [Data Preprocessing — cleaning, encoding, scaling, splitting](Lab01_Data_Preprocessing) | Titanic | Age imputed, Embarked rows dropped → 889 rows; one-hot + StandardScaler; 711 / 178 split | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab01_Data_Preprocessing/Lab01_Data_Preprocessing.ipynb) |
| 02 | [Simple & Multiple Linear Regression](Lab02_Linear_Regression) | Diabetes (sklearn) | R² 0.23 (BMI only) → **0.45** (10 features) | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab02_Linear_Regression/Lab02_Linear_Regression.ipynb) |
| 03 | [Logistic Regression](Lab03_Logistic_Regression) | Breast Cancer Wisconsin | **98.25 %** accuracy, ROC-AUC 0.995 | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab03_Logistic_Regression/Lab03_Logistic_Regression.ipynb) |
| 04 | [Decision Tree Classifier](Lab04_Decision_Tree) | Iris | 93.3 % (Gini); Gini vs Entropy, pruning study | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab04_Decision_Tree/Lab04_Decision_Tree_Classifier.ipynb) |
| 05 | [Random Forest Classifier](Lab05_Random_Forest) | Titanic | **81.6 %** test, 83.2 % CV vs 77.1 % for a single tree | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab05_Random_Forest/Lab05_Random_Forest.ipynb) |
| 06 | [Support Vector Machine + Grid Search](Lab06_SVM) | Breast Cancer Wisconsin | Best: linear, C = 0.1 → **98.25 %** test | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab06_SVM/Lab06_SVM_Classifier.ipynb) |
| 07 | [Open-Ended Lab — House Price & Category Prediction](Lab07_Open_Ended_House_Price) | Kaggle House Prices (Ames) | Linear Regression R² **0.926**; RF category accuracy 82.2 % | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab07_Open_Ended_House_Price/Lab07_House_Price_Category_Prediction.ipynb) |
| 08 | [K-Nearest Neighbors](Lab08_KNN) | Breast Cancer Wisconsin | K = 3 → **98.25 %**; CV-chosen K = 10; scaling worth +3.5 pts | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab08_KNN/Lab08_KNN_Classifier.ipynb) |
| 09 | [Naïve Bayes (Gaussian)](Lab09_Naive_Bayes) | Iris | **96.7 %** accuracy + unseen-flower prediction | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab09_Naive_Bayes/Lab09_Naive_Bayes_Classifier.ipynb) |
| 10 | [K-Means Clustering](Lab10_KMeans_Clustering) | Iris | Elbow → K = 3, ARI 0.620, silhouette 0.460 | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab10_KMeans_Clustering/Lab10_KMeans_Clustering.ipynb) |
| 11 | [Hierarchical Agglomerative Clustering](Lab11_Hierarchical_Clustering) | Iris | Dendrograms, 4 linkages compared; Ward ARI 0.615 | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab11_Hierarchical_Clustering/Lab11_Hierarchical_Agglomerative_Clustering.ipynb) |
| 12 | [ML × AR — Real-Time Object Classification Overlay](Lab12_ML_AR_Object_Classification) | MobileNetV2 (ImageNet, ONNX) | World-anchored AR labels coloured by confidence; INT8 model 3.6× smaller & faster; Unity C# script | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab12_ML_AR_Object_Classification/Lab12_ML_AR_Realtime_Object_Classification.ipynb) |
| 13 | [ML × AR — Gesture Recognition](Lab13_ML_AR_Gesture_Recognition) | 21-point hand keypoints (12 students × 10 × 3 gestures) | ≈ 95 % on unseen users; vote smoothing removes flicker; menu / close / highlight AR demo | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab13_ML_AR_Gesture_Recognition/Lab13_ML_AR_Gesture_Recognition.ipynb) |
| 14 | [Complex Computing Activity — **MedSight** medical assistant](Lab14_CCA_MedSight) | 5 clinical datasets | Test ROC-AUC: Cancer 0.986 · Heart 0.934 · Diabetes 0.876 · Liver 0.784; SHAP, calibration, triage, live app | [![Colab](https://colab.research.google.com/assets/colab-badge.svg)](https://colab.research.google.com/github/M-Haris346/ML-LABS/blob/main/Lab14_CCA_MedSight/Lab14_CCA_MedSight_End_to_End_Medical_Assistant.ipynb) |

## 🎬 Demos

| Lab 12 — AR object labels | Lab 13 — gesture-controlled AR |
|---|---|
| ![AR overlay](Lab12_ML_AR_Object_Classification/outputs/ar_overlay_demo.gif) | ![Gesture AR](Lab13_ML_AR_Gesture_Recognition/outputs/gesture_ar_demo.gif) |

## 🗂️ Repository structure
```
ML-LABS/
├── LabNN_<Topic>/                 one folder per lab
│   └── LabNN_<Topic>.ipynb        notebook with code, explanations and saved outputs
├── Lab12_ML_AR_Object_Classification/
│   ├── unity/ARObjectClassifier.cs   Unity AR Foundation + Barracuda script
│   └── outputs/                      demo video + GIF
├── Lab13_ML_AR_Gesture_Recognition/outputs/   demo video + GIF
├── Lab14_CCA_MedSight/README.md   CCA project summary
├── docs/                          completed lab manual (PDF + DOCX)
└── requirements.txt
```

## ▶️ Run locally
```bash
git clone https://github.com/M-Haris346/ML-LABS.git
cd ML-LABS
pip install -r requirements.txt
jupyter lab
```
Lab 07 needs `train.csv` from the Kaggle *House Prices: Advanced Regression Techniques* competition (upload it to Colab when asked).

> Labs 12 and 13 target a Meta Quest Pro / Unity AR setup. Without that hardware, the notebooks reproduce the full ML pipeline in Python and simulate the AR passthrough; the Unity script is included for the headset build.
