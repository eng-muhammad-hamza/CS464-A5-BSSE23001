using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public readonly struct LevelLook
{
    public readonly Color sun;
    public readonly float intensity;
    public readonly Color ambient;
    public readonly Color fog;
    public readonly float fogDensity;

    public LevelLook(uint sunHex, float sunIntensity, uint ambientHex, uint fogHex, float density)
    {
        sun = fromHex(sunHex);
        intensity = sunIntensity;
        ambient = fromHex(ambientHex);
        fog = fromHex(fogHex);
        fogDensity = density;
    }

    static Color fromHex(uint hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
}

public class LevelLighting : MonoBehaviour
{
    public static readonly LevelLook[] looks =
    {
        new LevelLook(0xFFFFFF, 0.60f, 0x4A5568, 0x000000, 0f),
        new LevelLook(0xFFE9C8, 1.10f, 0x6E86A8, 0x9AA9BE, 0f),
        new LevelLook(0xFFC178, 0.95f, 0x5A6B8C, 0xC0B49E, 0.004f),
        new LevelLook(0x4A5A78, 0.28f, 0x232C44, 0x0E131C, 0.010f),
        new LevelLook(0xBFE6FF, 0.55f, 0x3E5C78, 0x16324A, 0.020f),
        new LevelLook(0xC8CFDC, 0.50f, 0x55606E, 0x3A4048, 0.030f)
    };

    [SerializeField] Light sun;
    [SerializeField] float riseSeconds = 1.5f;
    [SerializeField] bool riseOnStart = true;

    LevelLook look;

    public float targetIntensity => look.intensity;

    void Awake()
    {
        int index = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        if (SceneManager.GetActiveScene().buildIndex >= looks.Length) index = 0;
        look = looks[index];

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun == null) return;
        sun.type = LightType.Directional;
        sun.color = look.sun;
        sun.intensity = riseOnStart ? 0f : look.intensity;
    }

    void Start()
    {
        if (sun != null && riseOnStart) StartCoroutine(raiseSun());
    }

    IEnumerator raiseSun()
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, riseSeconds);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, look.intensity, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        sun.intensity = look.intensity;
    }
}
