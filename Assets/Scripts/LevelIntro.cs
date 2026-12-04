using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    [SerializeField] HingeDoor door;
    [SerializeField] float doorAtSeconds = 0.9f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        if (door != null) door.setOpen(true);
    }
}
