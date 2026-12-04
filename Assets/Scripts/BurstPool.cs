using System.Collections.Generic;
using UnityEngine;

// the pickup bursts are made at Start and replayed, instead of Instantiate on every pickup
public class BurstPool : MonoBehaviour
{
    public static BurstPool Instance { get; private set; }

    [SerializeField] GameObject[] prefabs;      // coin burst, power-up burst
    [SerializeField] int prewarm = 3;

    readonly Dictionary<GameObject, List<ParticleSystem>> made = new Dictionary<GameObject, List<ParticleSystem>>();

    void Awake() => Instance = this;

    void Start()
    {
        foreach (GameObject prefab in prefabs)
            for (int i = 0; i < prewarm; i++) Make(prefab);
    }

    public void Play(GameObject prefab, Vector3 position)
    {
        if (!made.TryGetValue(prefab, out List<ParticleSystem> list) || list.Count == 0) { Show(Make(prefab), position); return; }
        for (int i = 0; i < list.Count; i++)
            if (!list[i].gameObject.activeSelf || !list[i].IsAlive(true)) { Show(list[i], position); return; }
        Show(Make(prefab), position);
    }

    void Show(ParticleSystem burst, Vector3 position)
    {
        burst.transform.position = position;
        burst.gameObject.SetActive(true);
        burst.Clear(true);
        burst.Play(true);
    }

    ParticleSystem Make(GameObject prefab)
    {
        GameObject copy = Instantiate(prefab, transform);
        ParticleSystem burst = copy.GetComponentInChildren<ParticleSystem>();
        ParticleSystem.MainModule main = burst.main;
        main.stopAction = ParticleSystemStopAction.None;     // the pool keeps it
        main.playOnAwake = false;
        copy.SetActive(false);
        if (!made.TryGetValue(prefab, out List<ParticleSystem> list)) made[prefab] = list = new List<ParticleSystem>();
        list.Add(burst);
        return burst;
    }
}
