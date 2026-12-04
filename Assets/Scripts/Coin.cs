using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] GameObject burst;      // a little particle pop
    [SerializeField] AudioClip pickup;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(value);
            SfxPlayer.Instance.Play(pickup);
            if (burst != null) BurstPool.Instance.Play(burst, transform.position);
            gameObject.SetActive(false);     // switched off, not destroyed: nothing to collect
        }
    }
}
