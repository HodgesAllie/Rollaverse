using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gate : MonoBehaviour
{
    [ReadOnly]
    public string sceneName;
    public string gateName;

    public MenuLocation location { get { return new MenuLocation(sceneName, gateName); } }

    public MenuLocation toLocation;



    public GameObject spawnPosition;
    public Vector3 getPosition()
    {
        return spawnPosition.transform.position;
    }
    public void Awake()
    {
        sceneName = SceneManager.GetActiveScene().name;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Player.Instance.gameObject)
        {
            Debug.Log($"Go to {toLocation.sceneName}, {toLocation.gateName} ----");
            GameManager.Instance.travel(toLocation, location);
        }
    }
}
