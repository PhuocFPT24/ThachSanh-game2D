using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveDaiBang : MonoBehaviour
{
    public GameObject active;
    public Active activeTimeline;
    private void Start()
    {
        active.SetActive(true);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        active.SetActive(true);
        if (collision.gameObject.CompareTag("Player"))
        {
            active.SetActive(false);
            // Kích hoạt timeline trận đấu Boss (Chế độ chuyển sang đánh nhau qua Timeline)
            activeTimeline.SetAndPlayTimeline(4);
        }
    }
}
