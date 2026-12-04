using UnityEngine;

// spin, bob and a phase from arithmetic: no clip and no Animator
public class PickupSpin : MonoBehaviour
{
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;     // bobs a second
    [SerializeField] float bobPhase;            // radians, different along a row
    [SerializeField] Transform visual;          // a child, so the trigger stays put

    Vector3 restingPosition;

    void Awake()
    {
        if (visual == null) visual = transform;
        restingPosition = visual.localPosition;
    }

    // pooled coins get their phase from the slot they are rented into
    public void SetPhase(float radians) => bobPhase = radians;

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = restingPosition + Vector3.up * bob;
    }
}
