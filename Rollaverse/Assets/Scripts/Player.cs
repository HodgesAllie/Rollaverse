using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public bool doKill = false;
    //public LevelController levelCtrl;
    //public float ComputerSpeedPercent;
    //public bool computerMode = false;
    public float ComputerInputTilt; //0-1
    public float Speed;
    public float maxSqrRollSpeed = 100;
    public float maxFallSpeed = 18;
    public float Sensitivity;

    public bool StartOnSpawn;
    public SpawnPoint spawnPoint;

    public bool paused = false;
    private Rigidbody rb;
    private void Awake()
    {
        //Creates Singleton
        if (Instance != null && Instance != this)
        {
            Debug.Log($"Player Object In Scene: {SceneManager.GetActiveScene().name}. Please replace with a Player Spawner.");
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (doKill)
        {
            doKill = false;
            Kill();
        }

    }

    public void stop(bool resetRotation = false)
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        if(resetRotation)
            transform.rotation = Quaternion.identity;
    }
    void FixedUpdate()
    {
        rb.isKinematic = paused;

        if (GameManager.Instance.playerComputerMode)
            ComputerUpdate();
        else
            PhoneUpdate();

        float velY = rb.velocity.y;
        if (velY < -maxFallSpeed)//Max Fall Speed
        {//TODO
            Debug.Log($"Falling Too Fast: {velY}");
            //rb.AddForce(new Vector3(rb.velocity.x, -maxFallSpeed, rb.velocity.z), ForceMode.VelocityChange);
            //rb.AddForce(Vector3.up * (-velY - maxFallSpeed));
        }
    }

    /// <summary>
    /// Player Controller on Computer
    /// </summary>
    private void ComputerUpdate()
    {
        Vector3 vel = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        //TODO: not efficient max speed method
        if (vel.sqrMagnitude < maxSqrRollSpeed)
        {
            Vector3 dir = Vector3.right * Input.GetAxis("Horizontal") + Vector3.forward * Input.GetAxis("Vertical");
            dir.Normalize();
            rb.AddForce(dir * Speed * ComputerInputTilt * (GameManager.Instance.playerSlowSpeed ? .25f : 1));
        }
    }

    /// <summary>
    /// Player Controller on Moblie
    /// </summary>
    private void PhoneUpdate()
    {
        if (Sensitivity == 0)
            Sensitivity = 0.00001f;
        else if (Sensitivity < 0)
            Sensitivity = Mathf.Abs(Sensitivity);

        Vector3 dir = Vector3.zero;
        dir.x = Mathf.Round(Input.acceleration.x * Sensitivity) / Sensitivity;
        dir.z = Mathf.Round(Input.acceleration.y * Sensitivity) / Sensitivity;
        if (dir.sqrMagnitude > 1)
            dir.Normalize();

        Vector3 vel = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        if (vel.sqrMagnitude < maxSqrRollSpeed)
            rb.AddForce(dir * Speed * (GameManager.Instance.playerSlowSpeed ? .25f : 1));
        //Debug.Log($"Accel: {Input.acceleration}");

    }

    /// <summary>
    /// Respawn the Player
    /// </summary>
    public void Kill()
    {
        spawnPoint.Spawn();
    }
}
