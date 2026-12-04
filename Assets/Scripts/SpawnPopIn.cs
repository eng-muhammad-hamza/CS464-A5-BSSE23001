using UnityEngine;

public class SpawnPopIn : MonoBehaviour
{
    [SerializeField] float popSeconds = 0.35f;
    [SerializeField] bool sparkleOnSpawn = true;
    Vector3 finalScale;
    float elapsedSeconds;
    bool finishedPop;

    void Awake() => finalScale = transform.localScale;

    void OnEnable()
    {
        elapsedSeconds = 0f;
        finishedPop = false;
        transform.localScale = Vector3.zero;
        if (sparkleOnSpawn) JuiceFx.burst(transform.position, Color.white, 8, 2f, 0.1f, 0.4f);
    }

    void Update()
    {
        if (finishedPop) return;
        elapsedSeconds += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedSeconds / popSeconds);
        transform.localScale = finalScale * easeOutBack(progress);
        if (progress >= 1f)
        {
            transform.localScale = finalScale;
            finishedPop = true;
        }
    }

    static float easeOutBack(float progress)
    {
        const float overshoot = 1.70158f;
        float shifted = progress - 1f;
        return 1f + (overshoot + 1f) * shifted * shifted * shifted + overshoot * shifted * shifted;
    }
}
