using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCompleteMenu : MonoBehaviour
{
    public static LevelCompleteMenu Instance { get; private set; }
    private void Awake()
    {
        //Creates Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void show(bool isVisible)
    {
        this.GetComponent<Canvas>().enabled = isVisible;
    }

    public void continueBtn()
    {
        Debug.Log("Continue");
        GameManager.Instance.exitLevel();
        show(false);
        GameManager.Instance.isPaused = false;
    }
    public void replayBtn()
    {
        Debug.Log("NEED TO IMPLEMENT REPLAY BUTTON");
        continueBtn();
    }
    public void menuBtn()
    {
        Debug.Log("NEED TO IMPLEMENT MENU BUTTON");
        continueBtn();
    }
}
