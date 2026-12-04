using System;
using System.Collections;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

// my measuring tool. It only wakes in a development build started with a command line argument:
//   -measure before -level 1   records 600 frames and writes before.txt and before-framestats.png
//   -tour                      saves one screenshot of the menu and of each level
public class FrameRecorder : MonoBehaviour
{
    const int Frames = 600;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!Debug.isDebugBuild || Application.isEditor) return;
        string[] args = Environment.GetCommandLineArgs();
        bool tour = Array.IndexOf(args, "-tour") >= 0;
        int m = Array.IndexOf(args, "-measure");
        if (!tour && m < 0) return;

        var go = new GameObject("FrameRecorder");
        DontDestroyOnLoad(go);
        var recorder = go.AddComponent<FrameRecorder>();
        int l = Array.IndexOf(args, "-level");
        int level = l >= 0 ? int.Parse(args[l + 1]) : 1;
        Screen.SetResolution(1280, 720, false);
        Application.runInBackground = true;
        recorder.StartCoroutine(tour ? recorder.Tour() : recorder.Measure(args[m + 1], level));
    }

    static string Folder => Path.GetDirectoryName(Application.dataPath);

    IEnumerator Load(int index)
    {
        yield return null;
        SceneManager.LoadScene(index);
        yield return null;
    }

    IEnumerator Tour()
    {
        yield return new WaitForSecondsRealtime(3f);
        yield return Shot("menu.png");
        for (int level = 1; level <= 5; level++)
        {
            yield return Load(level);
            yield return new WaitForSecondsRealtime(6f);
            yield return Shot($"level-{level}.png");
        }
        Application.Quit();
    }

    IEnumerator Shot(string name)
    {
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(Folder, name));
        yield return new WaitForSecondsRealtime(1f);
    }

    IEnumerator Measure(string label, int level)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        yield return new WaitForSecondsRealtime(2f);
        yield return Load(level);
        yield return new WaitForSecondsRealtime(8f);     // past the intro, and the coin row is full

        var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        CoinStream stream = FindAnyObjectByType<CoinStream>();
        var ms = new float[Frames];
        var bytes = new long[Frames];
        var count = new long[Frames];
        var spawned = new bool[Frames];
        var collected = new bool[Frames];
        for (int i = 0; i < 5; i++) yield return null;

        int collections = GC.CollectionCount(0);
        for (int i = 0; i < Frames; i++)
        {
            yield return null;
            // all of these describe the frame that has just finished
            ms[i] = Time.unscaledDeltaTime * 1000f;
            bytes[i] = gc.LastValue;
            count[i] = batches.LastValue;
            spawned[i] = stream != null && stream.LastSpawnFrame == Time.frameCount - 1;
            int now = GC.CollectionCount(0);
            collected[i] = now != collections;
            collections = now;
        }
        batches.Dispose();
        gc.Dispose();

        float sum = 0f;
        int worst = 0, spawnFrames = 0, collectedFrames = 0;
        long spawnBytes = 0, otherBytes = 0, batchSum = 0;
        for (int i = 0; i < Frames; i++)
        {
            sum += ms[i];
            batchSum += count[i];
            if (ms[i] > ms[worst]) worst = i;
            if (collected[i]) collectedFrames++;
            if (spawned[i]) { spawnFrames++; spawnBytes += bytes[i]; }
            else otherBytes += bytes[i];
        }
        var sorted = (long[])bytes.Clone();
        Array.Sort(sorted);

        var s = new StringBuilder();
        s.AppendLine($"label {label}, level {level}, {Frames} frames, {Screen.width}x{Screen.height}, vSync off");
        s.AppendLine($"machine {SystemInfo.processorType} / {SystemInfo.graphicsDeviceName}");
        s.AppendLine($"average frame ms {sum / Frames:0.00}");
        s.AppendLine($"worst frame ms {ms[worst]:0.00} at index {worst}, spawn {spawned[worst]}, GC collection {collected[worst]}, GC bytes {bytes[worst]}");
        s.AppendLine($"batches average {(float)batchSum / Frames:0.0}");
        s.AppendLine($"spawn frames {spawnFrames}, average GC bytes in a spawn frame {(spawnFrames > 0 ? spawnBytes / spawnFrames : 0)}");
        s.AppendLine($"other frames average GC bytes {otherBytes / Math.Max(1, Frames - spawnFrames)}, median of all frames {sorted[Frames / 2]}");
        s.AppendLine($"frames with a GC collection {collectedFrames}");
        s.AppendLine("index,ms,gcBytes,batches,spawn,collection");
        for (int i = 0; i < Frames; i++) s.AppendLine($"{i},{ms[i]:0.00},{bytes[i]},{count[i]},{(spawned[i] ? 1 : 0)},{(collected[i] ? 1 : 0)}");
        File.WriteAllText(Path.Combine(Folder, label + ".txt"), s.ToString());

        yield return new WaitForSecondsRealtime(1f);
        yield return Shot(label + "-framestats.png");

        // how much of what is left belongs to the overlay itself: the same count with it switched off
        FrameStats panel = FindAnyObjectByType<FrameStats>();
        if (panel != null) panel.enabled = false;
        yield return new WaitForSecondsRealtime(1f);
        var gcOff = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        var off = new long[300];
        for (int i = 0; i < 5; i++) yield return null;
        for (int i = 0; i < off.Length; i++) { yield return null; off[i] = gcOff.LastValue; }
        gcOff.Dispose();
        Array.Sort(off);
        File.WriteAllText(Path.Combine(Folder, label + "-panel-off.txt"),
            $"FrameStats off, {off.Length} frames: median GC bytes {off[off.Length / 2]}, min {off[0]}, max {off[off.Length - 1]}");
        Application.Quit();
    }
}
