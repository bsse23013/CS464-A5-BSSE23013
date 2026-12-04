using System.Collections.Generic;
using UnityEngine;

// the row of beacon coins over the goal: one appears every spawnEvery seconds and lasts lifetime seconds.
// usePool off is the "before" of my measurement (Instantiate and Destroy), on is the fix
public class CoinStream : MonoBehaviour
{
    [SerializeField] PickupPool pool;
    [SerializeField] PickupSpin prefab;
    [SerializeField] bool usePool = true;
    [SerializeField] float spawnEvery = 0.5f;
    [SerializeField] float lifetime = 5f;
    [SerializeField] int slots = 10;
    [SerializeField] float spacing = 0.6f;
    [SerializeField] float phaseStep = 1.1f;     // radians between neighbours

    struct Live { public PickupSpin item; public float until; }

    readonly Queue<Live> live = new Queue<Live>(32);   // sized once, so it never grows in play
    float nextSpawnAt;
    int slot;

    public int LastSpawnFrame { get; private set; } = -1;

    void Update()
    {
        if (usePool)
            while (live.Count > 0 && Time.time >= live.Peek().until)
                pool.Return(live.Dequeue().item);

        if (Time.time < nextSpawnAt) return;
        nextSpawnAt = Time.time + spawnEvery;

        Vector3 position = transform.position + Vector3.right * ((slot - (slots - 1) * 0.5f) * spacing);
        PickupSpin coin;
        if (usePool)
        {
            coin = pool.Rent(position);
            live.Enqueue(new Live { item = coin, until = Time.time + lifetime });
        }
        else
        {
            coin = Instantiate(prefab, position, prefab.transform.rotation);
            Destroy(coin.gameObject, lifetime);
        }
        coin.SetPhase(slot * phaseStep);
        slot = (slot + 1) % slots;
        LastSpawnFrame = Time.frameCount;
    }
}
