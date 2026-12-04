using UnityEngine;

public class LampBreath : MonoBehaviour
{
    [SerializeField] Light lamp;
    [SerializeField] float breathSpeed = 1.4f;
    [SerializeField] float breathAmount = 0.25f;
    [SerializeField] float seed = 0f;
    float baseIntensity;

    void Awake()
    {
        if (lamp == null) lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * breathSpeed) * 2f - 1f;
        lamp.intensity = baseIntensity * (1f + noise * breathAmount);
    }
}
