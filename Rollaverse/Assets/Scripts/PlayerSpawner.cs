using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Placed down to indicate the default position/rotation/scale for the room
/// </summary>
[SelectionBase]
public class PlayerSpawner : MonoBehaviour
{
    //public int ID;
    public static PlayerSpawner Instance;
    public GameObject PlayerPrefab;
    public GameObject ghost;
    private void Awake()
    {
        //Debug.Log($"PlayerSpawner.Awake() Id: {ID}");
        //Creates Singleton
        if (Instance != null && Instance != this)
        {
            //Debug.Log($"Player Spawner Destroyed Id: {ID}");
            Destroy(gameObject);
        }
        else
        {
            //Debug.Log($"Player Spawner Instance Set Id: {ID}");
            Instance = this;
        }
        if (Player.Instance == null)
            spawnPlayer();
        if (ghost != null)
            Destroy(ghost);
    }

    public void spawnPlayer()
    {
        GameObject player = Instantiate(PlayerPrefab);
        setPlayerTransform();
    }

    /// <summary>
    /// Sets transform of player.
    /// </summary>
    /// <param name="position">Set position?</param>
    /// <param name="rotation">Set rotation?</param>
    /// <param name="scale">Set scale?</param>
    public void setPlayerTransform(bool position = true, bool rotation = true, bool scale = true, bool camera = true)
    {
        if (Player.Instance == null)
            return;
        if (position)
            Player.Instance.transform.position = transform.position;
        if (rotation)
            Player.Instance.transform.rotation = transform.rotation;
        if (scale)
            Player.Instance.transform.localScale = transform.localScale;
        if (camera && CameraCtrl.Instance != null)
            CameraCtrl.Instance.moveToPlayer();
    }
}
