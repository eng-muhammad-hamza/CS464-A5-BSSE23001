using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshesPerSecond = 4f;
    [SerializeField] bool developmentBuildOnly = true;

    ProfilerRecorder batches;
    ProfilerRecorder gcAllocated;
    readonly StringBuilder builder = new StringBuilder(192);
    float frameTimeSum;
    float worstFrameSeconds;
    long worstGcBytes;
    int frameCount;
    float runSeconds;
    int runFrames;
    float runWorstSeconds;
    long runWorstGcBytes;
    float nextRefreshAt;

    void Awake()
    {
        if (label == null) label = GetComponentInChildren<TMP_Text>(true);
        if (developmentBuildOnly && !Debug.isDebugBuild) gameObject.SetActive(false);
        if (transform is RectTransform panel) panel.sizeDelta = new Vector2(Mathf.Max(panel.sizeDelta.x, 760f), 130f);
    }

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAllocated = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        nextRefreshAt = Time.unscaledTime;
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAllocated.Dispose();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        frameTimeSum += dt;
        frameCount++;
        if (dt > worstFrameSeconds) worstFrameSeconds = dt;
        long gcNow = gcAllocated.Valid ? gcAllocated.LastValue : 0L;
        if (gcNow > worstGcBytes) worstGcBytes = gcNow;
        if (Input.GetKeyDown(KeyCode.F8))
        {
            runSeconds = 0f;
            runFrames = 0;
            runWorstSeconds = 0f;
            runWorstGcBytes = 0L;
        }
        runSeconds += dt;
        runFrames++;
        if (dt > runWorstSeconds) runWorstSeconds = dt;
        if (gcNow > runWorstGcBytes) runWorstGcBytes = gcNow;
        if (Time.unscaledTime < nextRefreshAt || label == null) return;
        nextRefreshAt = Time.unscaledTime + 1f / Mathf.Max(0.5f, refreshesPerSecond);

        float averageMs = frameTimeSum / Mathf.Max(1, frameCount) * 1000f;
        builder.Clear();
        builder.Append("frame ");
        appendTenths(averageMs);
        builder.Append(" ms  worst ");
        appendTenths(worstFrameSeconds * 1000f);
        builder.Append(" ms\nbatches ");
        appendNumber(batches.Valid ? batches.LastValue : 0L);
        builder.Append("\nGC ");
        appendNumber(worstGcBytes);
        builder.Append(" B\nrun avg ");
        appendTenths(runSeconds / Mathf.Max(1, runFrames) * 1000f);
        builder.Append(" ms  worst ");
        appendTenths(runWorstSeconds * 1000f);
        builder.Append(" ms  GC max ");
        appendNumber(runWorstGcBytes);
        builder.Append(" B  (F8 resets)");
        label.SetText(builder);

        frameTimeSum = 0f;
        frameCount = 0;
        worstFrameSeconds = 0f;
        worstGcBytes = 0L;
    }

    void appendTenths(float value)
    {
        long tenths = (long)(value * 10f + 0.5f);
        appendNumber(tenths / 10);
        builder.Append('.');
        builder.Append((char)('0' + (int)(tenths % 10)));
    }

    void appendNumber(long value)
    {
        if (value < 0) { builder.Append('-'); value = -value; }
        long divisor = 1;
        while (value / divisor >= 10) divisor *= 10;
        while (divisor > 0)
        {
            builder.Append((char)('0' + (int)(value / divisor % 10)));
            divisor /= 10;
        }
    }
}
