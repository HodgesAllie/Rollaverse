using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : MonoBehaviour
{
    //TODO: Update this class.

    public static CameraCtrl Instance;

    public bool cameraDelay = false;
    public float CameraSpeed = 10;
    public float CameraFallSpeed = 20;
    public float moveSensitivityX = 1.0f;
    public float moveSensitivityY = 1.0f;

    public float offset = 10;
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

    void Start()
    {
        moveToPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        float y = Player.Instance.transform.position.y + offset;

        Vector3 XZ = Vector3.MoveTowards(transform.position,
            new Vector3(Player.Instance.transform.position.x, y, Player.Instance.transform.position.z),
            CameraSpeed * (cameraDelay ? 1 : 100) * Time.deltaTime);
        Vector3 Y = Vector3.MoveTowards(transform.position,
            new Vector3(Player.Instance.transform.position.x, y, Player.Instance.transform.position.z),
            CameraFallSpeed * (cameraDelay ? 1 : 100) * Time.deltaTime);
        transform.position = new Vector3(XZ.x, Y.y, XZ.z);

    }

    public void moveToPlayer()
    {
        if (Player.Instance != null)
        {
            transform.position = new Vector3(
                Player.Instance.transform.position.x,
                Player.Instance.transform.position.y + offset,
                Player.Instance.transform.position.z);
        }
    }

    /// <summary>
    /// Sets the near clip plane to be near/far ClipHeight above the ground
    /// </summary>
    /// <param name="nearClipHeight">Max height above the ground the camera can see. 0 is ground. Pos+ is above ground. Neg- is bellow ground</param>
    /// <param name="farClipHeight">Max height above the ground the camera can see. 0 is ground. Pos+ is above ground. Neg- is bellow ground</param>
    public void setCameraClip(float nearClipHeight, float farClipHeight)
    {
        Camera cam = GetComponent<Camera>();
        cam.nearClipPlane = offset + Player.Instance.transform.localScale.y - nearClipHeight;
        cam.farClipPlane = offset + Player.Instance.transform.localScale.y - farClipHeight;
    }
}

public class CameraSettings
{

}