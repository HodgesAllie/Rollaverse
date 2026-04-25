using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public MenuLocation previousLocation;

    public bool isPaused = false;

    public int unlock = 0;
    public List<string> unlocks = new List<string>();

    public bool playerComputerMode = false;
    public bool playerSlowSpeed = false;

    public float defaultCameraNearClipHeight = 0.3f;
    public float defaultCameraFarClipHeight = -1;
    public bool show = false;
    public void Update()
    {
        Time.timeScale = isPaused ? 0 : 1;
        if (show)
        {
            LevelCompleteMenu.Instance.show(true);
            show = false;
        }
    }


    /// <summary>
    /// Loads scene and places the player in the correct spot
    /// </summary>
    /// <param name="toLocation">Gate the player is going to.</param>
    /// <param name="fromLocation">Gate the player just entered.</param>
    public void travel(MenuLocation toLocation, MenuLocation fromLocation)
    {

        StartCoroutine(travelCorutine(toLocation));
        previousLocation = fromLocation;
    }
    private IEnumerator travelCorutine(MenuLocation toLocation)
    {
        //temporarly disable collisions on player (otherwise it could trigger something in the next scene)
        Collider collider = Player.Instance.GetComponent<Collider>();
        collider.enabled = false;
        Log("Corutine Started");

        Log("CanLoad = " + Application.CanStreamedLevelBeLoaded(toLocation.sceneName) + ": " + toLocation.sceneName);
        //Check if level can be loaded
        if (!Application.CanStreamedLevelBeLoaded(toLocation.sceneName))
        {
            collider.enabled = true;
            yield break;
        }

        //Load level async
        AsyncOperation asyncLoadLevel = SceneManager.LoadSceneAsync(toLocation.sceneName, LoadSceneMode.Single);

        //Stop player
        if (Player.Instance != null) { }
            Player.Instance.stop();
        

        //wait for level to load
        while (!asyncLoadLevel.isDone)
        {
            yield return null;
        }

        yield return new WaitForEndOfFrame(); //wait for all objects in scene to run their awake function
        Player.Instance.GetComponent<Collider>().enabled = true;

        if (LevelManager.Instance != null)//Level Manager will place player in correct spot
        {
            collider.enabled = true;
            yield break;
        }

        Log("Setting Player Positoin");
        //Place player at correct gate
        Vector3? gate = findGate(toLocation);
        if (gate != null)
        {
            Player.Instance.transform.position = (Vector3)gate;
        }
        else if (PlayerSpawner.Instance != null)
        {
            Log($"Spawing to default location: ({toLocation.sceneName}, {toLocation.gateName}) does not exist.");
            Log(PlayerSpawner.Instance.transform.position);
            PlayerSpawner.Instance.setPlayerTransform();
        }
        else
        {
            Debug.LogWarning($"No place to spawn player: ({toLocation.sceneName}, {toLocation.gateName}) " +
                $"does not exist and no default position exists (PlayerSpawner == null).");
            Player.Instance.transform.position = Vector3.zero;
        }
        //MoveCamera
        if (CameraCtrl.Instance != null)
        {
            CameraCtrl.Instance.moveToPlayer();
            if (LevelManager.Instance == null)
                CameraCtrl.Instance.setCameraClip(defaultCameraNearClipHeight, defaultCameraFarClipHeight);
        }
            
    }
    Vector3? findGate(MenuLocation toLocation)
    {
        GameObject[] gates = GameObject.FindGameObjectsWithTag("Gate");
        foreach (GameObject g in gates)
        {
            Gate gate = g.GetComponent<Gate>();
            if (gate != null && gate.gateName == toLocation.gateName)
            {
                return gate.getPosition();
            }
        }
        return null;
    }

    /// <summary>
    /// Travel to the previousLocation in menu
    /// </summary>
    public void exitLevel()
    {
        if (previousLocation != null)
            travel(previousLocation, null);
        else
        {
            Debug.LogWarning("No Previous Location!");
            exitToMenu();
        }

    }
    public void exitToMenu()
    {
        Debug.Log("GameManager.exitToMenu: need to implement.");
        //SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public bool enableLogging = false;
    public void Log(object msg)
    {
        Debug.Log(msg);
    }


    /// <summary>
    /// sets the unlock. Gates that are less that or equal too unlock can open
    /// </summary>
    /// <param name="unlock"></param>
    public void generalUnlock(int unlock)
    {
        this.unlock = unlock > this.unlock ? unlock : this.unlock;
    }

    /// <summary>
    /// sets specific unlocks. Gates that have string listed in unlocks can open
    /// </summary>
    /// <param name="unlock"></param>
    public void specificUnlock(string unlock)
    {
        if (!unlocks.Contains(unlock))
        {
            unlocks.Add(unlock);
        }
    }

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
            //Bring in singleton objects from Canvas Scene
            SceneManager.LoadSceneAsync("Canvas", LoadSceneMode.Additive);
            SceneManager.UnloadSceneAsync("Canvas");
        }
    }
}

[System.Serializable]
public class MenuLocation
{
    public string sceneName;
    public string gateName;
    public MenuLocation(string sceneName, string gateName)
    {
        this.sceneName = sceneName;
        this.gateName = gateName;
    }
}
/*
public class MenuLocation
{
    public string sceneName;
    public Vector3 spawnPosition;
    public MenuLocation(string sceneName, Vector3 spawnPosition)
    {
        this.sceneName = sceneName;
        this.spawnPosition = spawnPosition;
    }
}
*/
