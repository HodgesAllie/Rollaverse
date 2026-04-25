using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    public int unlock = 0;
    public string specificUnlock = "";

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Player.Instance.gameObject)
        {
            GameManager.Instance.generalUnlock(unlock);
            GameManager.Instance.specificUnlock(specificUnlock);
            GameManager.Instance.isPaused = true;
            LevelCompleteMenu.Instance.show(true);
        }
    }
}
