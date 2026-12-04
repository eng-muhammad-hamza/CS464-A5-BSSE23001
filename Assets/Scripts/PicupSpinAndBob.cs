using UnityEngine;

public class PickupSpinAndBob : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;
    [SerializeField] float bobPhase = 0f;
    Vector3 restingLocalPosition;

    void Awake()
    {
        if (visual == null) visual = transform;
    }

    void OnEnable() => restingLocalPosition = visual.localPosition;

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = restingLocalPosition + new Vector3(0f, bob, 0f);
    }
}
