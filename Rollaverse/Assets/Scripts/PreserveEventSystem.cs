using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreserveEventSystem : MonoBehaviour
{
    public static PreserveEventSystem Instance { get; private set; }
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
}
