using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class SpawnPoint : MonoBehaviour
{
    public float height = 0;
    protected bool isBlank = false;

    /// <summary>
    /// spawns player at this spawn point
    /// </summary>
    public void Spawn()
    {
        SpawnPlayer(getSpawnPosition(Player.Instance.transform.localScale.y / 2));
    }

    /// <summary>
    /// Returns the position to spawn
    /// </summary>
    /// <returns></returns>
    Vector3 getSpawnPosition(float yOffset)
    {
        if (isBlank)
            return transform.position;
        else
        {
            float platform = 0;
            if (transform.childCount >= 0 && transform.GetChild(0).name.ToLower() == "platform")
                platform = transform.GetChild(0).transform.localScale.y;

            return new Vector3(transform.position.x, transform.position.y + yOffset + platform + height, transform.position.z);
        }

    }

    public static void SpawnPlayer(Vector3 position)
    {
        Player p = Player.Instance;
        Rigidbody r = p.GetComponent<Rigidbody>();
        p.stop();
        //reset player rotation
        if (PlayerSpawner.Instance != null)
            PlayerSpawner.Instance.setPlayerTransform(false, true, false, false);
        else
            Player.Instance.transform.rotation = Quaternion.identity;

        p.transform.position = position;
    }

    public void SetSpawn()
    {
        Player.Instance.spawnPoint = this;
    }

    public static SpawnPoint createBlankSpawnPoint(Vector3 position)
    {
        GameObject sp = new GameObject();
        sp.transform.position = position;
        SpawnPoint script = sp.AddComponent<SpawnPoint>();
        script.isBlank = true;

        return script;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() == Player.Instance)
        {
            SetSpawn();
        }
    }
}
