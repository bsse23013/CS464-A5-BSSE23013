using UnityEngine;

// called by an Animation Event in each door clip, so the sound lands on the clip's frame
public class DoorClunk : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip clunk;
    [SerializeField] ParticleSystem dust;

    public void Clunk(string what)
    {
        bool shut = what == "door-shut";
        if (source != null && clunk != null) source.PlayOneShot(clunk, shut ? 1f : 0.4f);
        if (dust != null && shut) dust.Play();
    }
}
