using UnityEngine;

public class HingeDoor : MonoBehaviour
{
    static readonly int openId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] float openRange = 3f;
    [SerializeField] float closeDelaySeconds = 1.5f;
    [SerializeField] KeyCode useKey = KeyCode.E;
    [SerializeField] bool opensOnApproach = true;
    [SerializeField] AudioClip latchClip;
    [SerializeField] AudioClip shutClip;

    Transform player;
    float leftAt = -1f;

    public bool isOpen { get; private set; }

    void Start()
    {
        PlayerController controller = FindAnyObjectByType<PlayerController>();
        if (controller != null) player = controller.transform;
    }

    public void setOpen(bool value)
    {
        isOpen = value;
        leftAt = -1f;
        animator.SetBool(openId, value);
    }

    void Update()
    {
        if (player == null) return;
        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        bool inRange = offset.sqrMagnitude <= openRange * openRange;

        if (!isOpen)
        {
            if (inRange && (opensOnApproach || Input.GetKeyDown(useKey))) setOpen(true);
            return;
        }

        if (inRange) leftAt = -1f;
        else if (leftAt < 0f) leftAt = Time.time;
        else if (Time.time - leftAt >= closeDelaySeconds) setOpen(false);
    }

    public void playDoorSound(string soundName)
    {
        if (SfxPlayer.instance == null) return;
        if (soundName == "door-open") SfxPlayer.instance.play(latchClip, 1f, false);
        else if (soundName == "door-shut") SfxPlayer.instance.play(shutClip, 1f, false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.4f, 0.9f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, openRange);
    }
}
