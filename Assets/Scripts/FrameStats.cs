using Unity.Profiling;
using UnityEngine;

// the Profiler's own counters in the corner of a development build, rebuilt four times a second
public class FrameStats : MonoBehaviour
{
    [SerializeField] int batchesWarn = 100;
    [SerializeField] int gcWarn = 256;
    // on is the "before" of my measurement: IMGUI's layout pass allocates every frame, and GUI.Label needs none
    [SerializeField] bool guiLayout;

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;
    float smoothMs = 16.7f;
    float nextTextAt;
    string text = "";

    void OnEnable()
    {
        useGUILayout = guiLayout;
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        smoothMs += (Time.unscaledDeltaTime * 1000f - smoothMs) * 0.1f;
    }

    void OnGUI()
    {
        if (!Debug.isDebugBuild) return;
        if (Time.unscaledTime >= nextTextAt)
        {
            nextTextAt = Time.unscaledTime + 0.25f;
            text = $"{smoothMs:0.0} ms  ({1000f / Mathf.Max(smoothMs, 0.1f):0} fps)\n"
                 + $"batches      {batches.LastValue}{(batches.LastValue > batchesWarn ? "  <- high" : "")}\n"
                 + $"GC this frame  {gcAlloc.LastValue} B{(gcAlloc.LastValue > gcWarn ? "  <- high" : "")}";
        }
        // lower left, clear of the HUD's corners
        Rect box = new Rect(12, Screen.height * 0.62f, 240, 62);
        GUI.Box(box, GUIContent.none);
        GUI.Label(new Rect(box.x + 8, box.y + 4, box.width, box.height), text);
    }
}
