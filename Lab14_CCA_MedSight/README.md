# Lab 14 — Complex Computing Activity: MedSight 🩺

**End-to-End Multi-Disease Medical Assistant** — manual project idea #2 (*Medical Triage Assistant with Explainability*).

| | |
|---|---|
| Group | Mohammad Haris (24F-AI-130), Zeeshan Ahmed (24F-AI-215), Sapna Bai (24F-AI-150), Abeel Ahsan (24F-AI-155) |
| Project repository | https://github.com/ZeeshanAhmed215/End-to-End-Medical-Assistant |
| Live Streamlit app | https://zeeshanahmed215-end-to-end-medical-assistant-app-fkeciy.streamlit.app/ |
| Lab notebook | [`Lab14_CCA_MedSight_End_to_End_Medical_Assistant.ipynb`](Lab14_CCA_MedSight_End_to_End_Medical_Assistant.ipynb) |

The notebook loads the project's five datasets directly from the project repository and rebuilds the whole pipeline end-to-end:

1. **Data audit** — found an oversampled diabetes training file (460 unique of 2 460 rows), mislabelled cancer columns, a column-shifted symptom file and "0 = missing" values.
2. **Leakage-safe preprocessing** — median imputation → scaling → SMOTE inside `imblearn` pipelines.
3. **7 classifiers × 4 diseases** — Logistic Regression, Naïve Bayes, KNN, SVM, Decision Tree, Random Forest, soft voting; 5-fold CV ROC-AUC and recall.
4. **Hold-out evaluation** — accuracy, precision, recall, specificity, F1, ROC-AUC, PR-AUC, confusion matrices, ROC & PR curves; comparison with the repository's published numbers.
5. **Clinical threshold tuning** and **probability calibration** (reliability diagram, Brier score).
6. **Explainability** — permutation importance, SHAP summary + per-patient explanation, depth-3 surrogate rules for clinicians.
7. **Uncertainty-aware triage** — Low / Moderate / High bands + tree-disagreement referral flag.
8. **Symptom checker** — 41-disease classifier with top-3 output.
9. **Unsupervised phenotypes** — K-Means + hierarchical clustering of heart patients.
10. **Deployment** — Streamlit app, run instructions, ethics & limitations.

| Module | Accuracy | Recall | Specificity | ROC-AUC |
|---|---|---|---|---|
| Breast cancer | 97.1 % | 100 % | 95.5 % | 0.986 |
| Heart disease | 89.1 % | 91.2 % | 86.6 % | 0.934 |
| Diabetes | 82.8 % | 78.5 % | 84.7 % | 0.876 |
| Liver disease | 72.6 % | 81.9 % | 50.0 % | 0.784 |

> ⚠️ Educational decision-support prototype — not a diagnostic tool.
