using UnityEngine;

// the script decides when, the Animator Controller decides how
public class DoorAnimator : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;
    [SerializeField] bool oneWay;

    float leftAt = -1f;
    public bool IsOpen { get; private set; }

    void Reset()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null || animator == null || PauseMenu.IsPaused) return;
        bool away = Vector3.SqrMagnitude(player.position - transform.position) > range * range;
        if (!IsOpen)
        {
            if (!away && Input.GetKeyDown(KeyCode.E)) SetOpen(true);
            return;
        }
        if (oneWay) return;
        if (!away) { leftAt = -1f; return; }
        if (leftAt < 0f) { leftAt = Time.time; return; }
        if (Time.time - leftAt >= closeDelay) SetOpen(false);
    }

    // the only place that writes the parameter: the E key and the level intro both come through here
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }
}
