// ============================================================================
// LAB 12 — ML x AR: Real-Time Object Classification Overlay
// Name: Muhammad Haris Hassan | Roll No: 24F-AI-130 | BS AI, DUET Karachi
//
// Attach to an empty GameObject in an AR Foundation scene (AR Session + XR Origin).
// Requires: Unity 2021+, AR Foundation + ARCore/ARKit (or Quest passthrough),
//           Barracuda package (com.unity.barracuda) and MobileNetV2 .onnx imported as NNModel.
// Model input: 1x224x224x3, values in [-1, 1].  Output: 1001 logits (index 0 = background).
// ============================================================================
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.Barracuda;

public class ARObjectClassifier : MonoBehaviour
{
    [Header("Model")]
    public NNModel modelAsset;            // mobilenet_v2.onnx
    public TextAsset labelsFile;          // one class name per line (1001 lines)
    [Range(0.1f, 2f)] public float inferenceInterval = 0.5f;   // seconds between captures

    [Header("AR")]
    public Camera arCamera;
    public ARRaycastManager raycastManager;
    public GameObject labelPrefab;        // world-space TextMeshPro / TextMesh billboard
    public float minConfidence = 0.25f;

    private Model model;
    private IWorker worker;
    private string[] labels;
    private RenderTexture captureRT;
    private Texture2D captureTex;
    private float timer;
    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private readonly Dictionary<string, GameObject> anchoredLabels = new Dictionary<string, GameObject>();
    private TextMesh liveLabel;

    void Start()
    {
        model = ModelLoader.Load(modelAsset);
        worker = WorkerFactory.CreateWorker(WorkerFactory.Type.Auto, model);
        labels = labelsFile.text.Split('\n');
        captureRT = new RenderTexture(224, 224, 0);
        captureTex = new Texture2D(224, 224, TextureFormat.RGB24, false);

        // Task 1: floating "Detecting..." label 1 m in front of the user
        var go = Instantiate(labelPrefab, arCamera.transform.position + arCamera.transform.forward, Quaternion.identity);
        liveLabel = go.GetComponent<TextMesh>();
        liveLabel.text = "Detecting...";
    }

    void Update()
    {
        // keep the live label in front of the user and facing the camera
        liveLabel.transform.position = arCamera.transform.position + arCamera.transform.forward * 1.0f + Vector3.up * 0.15f;
        liveLabel.transform.rotation = Quaternion.LookRotation(liveLabel.transform.position - arCamera.transform.position);

        timer += Time.deltaTime;
        if (timer < inferenceInterval) return;          // Task 2: capture every 0.5 s
        timer = 0f;

        Texture2D frame = CaptureCameraFrame();
        using (Tensor input = Preprocess(frame))
        {
            worker.Execute(input);
            Tensor output = worker.PeekOutput();           // owned by the worker, do not dispose
            (string label, float conf) = GetTopPrediction(output);
            liveLabel.text = $"{label} ({conf * 100f:0}%)";
            liveLabel.color = ConfidenceColor(conf);       // Task 3: colour by confidence
            if (conf >= minConfidence) AnchorLabel(label, conf);
        }
    }

    // Render the AR camera into a 224x224 texture (centre of the view = reticle region)
    Texture2D CaptureCameraFrame()
    {
        var prev = arCamera.targetTexture;
        arCamera.targetTexture = captureRT;
        arCamera.Render();
        RenderTexture.active = captureRT;
        captureTex.ReadPixels(new Rect(0, 0, 224, 224), 0, 0);
        captureTex.Apply();
        arCamera.targetTexture = prev;
        RenderTexture.active = null;
        return captureTex;
    }

    // Normalise RGB [0,1] -> [-1,1] (MobileNetV2 preprocessing)
    Tensor Preprocess(Texture2D tex)
    {
        Color32[] px = tex.GetPixels32();
        float[] data = new float[224 * 224 * 3];
        for (int y = 0; y < 224; y++)
            for (int x = 0; x < 224; x++)
            {
                Color32 c = px[(223 - y) * 224 + x];       // flip vertically (Unity origin = bottom-left)
                int i = (y * 224 + x) * 3;
                data[i] = c.r / 127.5f - 1f;
                data[i + 1] = c.g / 127.5f - 1f;
                data[i + 2] = c.b / 127.5f - 1f;
            }
        return new Tensor(1, 224, 224, 3, data);
    }

    (string, float) GetTopPrediction(Tensor logits)
    {
        float max = float.MinValue; int best = 0;
        for (int i = 0; i < logits.length; i++) if (logits[i] > max) { max = logits[i]; best = i; }
        float sum = 0f;
        for (int i = 0; i < logits.length; i++) sum += Mathf.Exp(logits[i] - max);   // softmax
        float conf = 1f / sum;
        string name = best < labels.Length ? labels[best].Split(',')[0].Trim() : best.ToString();
        return (name, conf);
    }

    // Task 3: raycast from the screen centre and pin a label above the detected surface
    void AnchorLabel(string label, float conf)
    {
        var centre = new Vector2(Screen.width / 2f, Screen.height / 2f);
        if (!raycastManager.Raycast(centre, hits, TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint)) return;
        Vector3 pos = hits[0].pose.position + Vector3.up * 0.12f;

        if (!anchoredLabels.TryGetValue(label, out GameObject go))
        {
            go = Instantiate(labelPrefab, pos, Quaternion.identity);
            anchoredLabels[label] = go;                      // cache: no need to re-classify this object
        }
        go.transform.position = pos;
        go.transform.rotation = Quaternion.LookRotation(pos - arCamera.transform.position);
        var tm = go.GetComponent<TextMesh>();
        tm.text = $"{label}\n{conf * 100f:0}%";
        tm.color = ConfidenceColor(conf);
    }

    static Color ConfidenceColor(float c) =>
        c >= 0.5f ? new Color(0.18f, 0.8f, 0.44f) : (c >= 0.25f ? new Color(0.95f, 0.77f, 0.06f) : new Color(0.9f, 0.3f, 0.24f));

    void OnDestroy()
    {
        worker?.Dispose();
        if (captureRT != null) captureRT.Release();
    }
}
