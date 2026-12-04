using TMPro;
using UnityEngine;

public class PowerStatusHud : MonoBehaviour
{
    [SerializeField] bool showSpeedReadout = false;
    [SerializeField] GameObject panel;
    TMP_Text label;
    CanvasGroup panelGroup;
    PlayerController controller;
    bool showingText;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
        if (panel != null)
        {
            panelGroup = panel.GetComponent<CanvasGroup>();
            if (panelGroup == null) panelGroup = panel.AddComponent<CanvasGroup>();
            panelGroup.alpha = 0f;
        }
    }

    void Start() => controller = FindAnyObjectByType<PlayerController>();

    void Update()
    {
        if (controller == null) return;
        bool boosted = controller.isSpeedBoosted;
        if (boosted && showSpeedReadout)
            label.SetText("SPEED x{0:1}  {1:1}s\n{2:1} m/s", controller.currentSpeedMultiplier, controller.speedBoostSecondsRemaining, controller.flatSpeed);
        else if (boosted)
            label.SetText("SPEED x{0:1}  {1:1}s", controller.currentSpeedMultiplier, controller.speedBoostSecondsRemaining);
        else if (showSpeedReadout)
            label.SetText("{0:1} m/s", controller.flatSpeed);
        else if (showingText)
            label.SetText(string.Empty);

        bool hasText = boosted || showSpeedReadout;
        if (hasText != showingText)
        {
            showingText = hasText;
            if (panelGroup != null) panelGroup.alpha = hasText ? 1f : 0f;
        }
    }
}
