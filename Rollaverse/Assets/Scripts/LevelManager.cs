using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class in charge of changing level specific options including inital spawn, camera settings
/// </summary>
public class LevelManager : MonoBehaviour
{
    public bool spawnPlayerAtSpawner = false;
    public static LevelManager Instance;
    public MenuLocation previousLocation;
    public SpawnPoint spawn;

    //TODO replace with camera settings (floor max height/depth, camera focus/es)
    [Tooltip("Max height above the ground the camera can see. 0 is ground. Pos+ is above ground. Neg- is bellow ground")]
    public float cameraNearClipHeight;
    [Tooltip("Max height above the ground the camera can see. 0 is ground. Pos+ is above ground. Neg- is bellow ground")]
    public float cameraFarClipHeight;

    void Start()
    {
        if (spawn == null)
        {
            spawn = SpawnPoint.createBlankSpawnPoint(transform.position);
        }
        Player.Instance.spawnPoint = spawn;
        if(PlayerSpawner.Instance != null)
        {
            PlayerSpawner.Instance.setPlayerTransform(spawnPlayerAtSpawner);
        }
        spawn.Spawn();
        if (CameraCtrl.Instance != null)
        {
            //TODO
            //CameraCtrl.Instance.setCameraClip(cameraNearClipHeight, cameraFarClipHeight);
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
        }
    }
}

