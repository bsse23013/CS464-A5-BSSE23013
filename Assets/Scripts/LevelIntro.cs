using System.Collections;
using UnityEngine;

// the first two seconds: the sun comes up and the door opens, while the player can already move
public class LevelIntro : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] float fadeSeconds = 1.5f;
    [SerializeField] DoorAnimator door;
    [SerializeField] float doorAtSeconds = 0.9f;

    // Start, not Awake: LevelLighting has already written this level's intensity
    void Start()
    {
        if (sun != null) StartCoroutine(Rise(sun.intensity));
        if (door != null) StartCoroutine(OpenDoor());
    }

    IEnumerator Rise(float target)
    {
        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, target, t / fadeSeconds);
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true);
    }
}
