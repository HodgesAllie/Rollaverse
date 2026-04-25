using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Door : MonoBehaviour, IInputable
{
    public bool open;//Testing
    public bool close;
    public bool doChangeType;
    public enum DoorType
    {
        down, up, left, right,
        splitIn, splitOut, /*Like how double doors open*/
        drawInward, drawoutward,
        swingLeftInward, swingLeftOutward,
        swingRightInward, swingRightOutward,
        shrink, vanish,
    }
    public enum DoorState
    {
        closed, open, opening, closing
    }

    public DoorType startingType;
    public bool startOpen = false;
    [Tooltip("seconds")]
    public float timeToOpen = 1;
    [Tooltip("seconds")]
    public float timeToClose = 1;
    public Vector3 offset = Vector3.zero;
    public bool hideWhenOpen = true;

    [HideInInspector]
    public DoorType type { get; private set; }
    public DoorState state { get; private set; }
    public float percent; //0-1 (1 = open, 0 = closed)

    [Header("GameObjects")]
    public GameObject Parts;
    public GameObject leftParts;
    public GameObject rightParts;

    Vector3 oriScale;
    void Awake()
    {
        //Parts = transform.GetChild(0).gameObject;
        //leftParts = Parts.transform.GetChild(0).gameObject;
        //rightParts = Parts.transform.GetChild(1).gameObject;
        oriScale = Parts.transform.localScale;
    }
    void Start()
    {
        type = startingType;
        percent = startOpen ? 1 : 0;
        doorPercent(percent);
        state = startOpen ? DoorState.open : DoorState.closed;
    }
    // Update is called once per frame
    void Update()
    {
        #region'Testing'
        if (open)
        {
            open = false;
            state = DoorState.opening;
        }
        if (close)
        {
            close = false;
            state = DoorState.closing;
        }
        if (doChangeType)
        {
            doChangeType = false;
            changeType(startingType);
        }
        #endregion'Testing'

        if (state == DoorState.opening && percent != 1)
        {
            percent = Mathf.Clamp01(percent + (1 / timeToOpen * Time.deltaTime));
            doorPercent(percent);
            if (percent == 1)
                state = DoorState.open;
        }
        else if (state == DoorState.closing && percent != 0)
        {
            percent = Mathf.Clamp01(percent - (1 / timeToClose * Time.deltaTime));
            doorPercent(percent);
            if (percent == 0)
                state = DoorState.closed;
        }
        if (percent == 1 && hideWhenOpen && type != DoorType.vanish)
            setVisible(false);
        else if (type != DoorType.vanish)
            setVisible(true);

    }

    /// <summary>
    /// changes door rotation / scale / position according to to percent the door is open.
    /// </summary>
    /// <param name="percent">0-1 percent door is open. 1 = open, 0 = closed.</param>
    public void doorPercent(float percent)
    {
        
        //Vector3 pos = transform.position;
        Vector3 pivot = Vector3.zero;

        //used instead of (1-percent) in spots that cannot be zero (Scaling Doors)
        float per = 1 - percent;
        per = per == 0 ? 0.00001f : per;

        switch (type)
        {
            case DoorType.down:
                pivot = new Vector3(0, -.5f, .5f);//(f * .5f) - (u * .5f);
                ScaleAround(Parts, pivot, new Vector3(oriScale.x, oriScale.y * per, oriScale.z));
                break;
            case DoorType.up:
                pivot = new Vector3(0, .5f, .5f);//(f * .5f) + (u * .5f);
                ScaleAround(Parts, pivot, new Vector3(oriScale.x, oriScale.y * per, oriScale.z));
                break;
            case DoorType.left:
                pivot = new Vector3(-.5f, 0, .5f);//(f * .5f) - (r * .5f);
                ScaleAround(Parts, pivot, new Vector3(oriScale.x * per, oriScale.y, oriScale.z));
                break;
            case DoorType.right:
                pivot = new Vector3(.5f, 0, .5f);//(f * .5f) + (r * .5f);
                ScaleAround(Parts, pivot, new Vector3(oriScale.x * per, oriScale.y, oriScale.z));
                break;
            case DoorType.splitIn:
                //Left Parts
                pivot = new Vector3(-.5f, -.5f, .5f) + offset;
                RotateAround(leftParts, pivot, transform.up, percent);
                //Right Parts
                pivot = new Vector3(.5f, -.5f, .5f) + offset;
                RotateAround(rightParts, pivot, -transform.up, percent);
                break;
            case DoorType.splitOut:
                //Left Side
                pivot = new Vector3(-.5f, -.5f, .5f) + offset;
                RotateAround(leftParts, pivot, -transform.up, percent);
                //Right Side
                pivot = new Vector3(.5f, -.5f, .5f) + offset;
                RotateAround(rightParts, pivot, transform.up, percent);
                break;
            case DoorType.drawInward:
                pivot = new Vector3(0, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, -transform.right, percent);
                break;
            case DoorType.drawoutward:
                pivot = new Vector3(0, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, transform.right, percent);
                break;
            case DoorType.swingLeftInward:
                pivot = new Vector3(-.5f, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, transform.up, percent);
                break;
            case DoorType.swingLeftOutward:
                pivot = new Vector3(-.5f, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, -transform.up, percent);
                break;
            case DoorType.swingRightInward:
                pivot = new Vector3(.5f, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, -transform.up, percent);
                break;
            case DoorType.swingRightOutward:
                pivot = new Vector3(.5f, -.5f, .5f) + offset;
                RotateAround(Parts, pivot, transform.up, percent);
                break;
            case DoorType.shrink:
                pivot = new Vector3(0, 0, .5f) + offset;//(f * .5f) - (u * .5f);
                ScaleAround(Parts, pivot, new Vector3(oriScale.x * per, oriScale.y * per, oriScale.z));
                hideWhenOpen = true;
                break;
            case DoorType.vanish:
                Renderer[] rends = transform.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in rends)//fade
                {
                    r.material.color = new Color(r.material.color.r, r.material.color.g, r.material.color.b, (1 - percent));
                    r.GetComponent<Collider>().enabled = percent < .6f;
                }
                hideWhenOpen = true;
                break;
        }
    }

    /// <summary>
    /// Changes the door style/type
    /// </summary>
    /// <param name="t"></param>
    public void changeType(DoorType t)
    {
        doorPercent(0);
        type = t;
        doorPercent(percent);
    }

    /// <summary>
    /// toggle door rendered and collidable
    /// </summary>
    /// <param name="visible"></param>
    private void setVisible(bool visible)
    {
        Renderer[] rends = transform.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rends)
        {
            try
            {
                r.GetComponent<Renderer>().enabled = visible;
                r.GetComponent<Collider>().enabled = visible;
            }
            catch { }
        }
    }

    /// <summary>
    /// Scale relative to a point
    /// </summary>
    /// <param name="target"></param>
    /// <param name="pivot"></param>
    /// <param name="newScale"></param>
    public void ScaleAround(GameObject target, Vector3 pivot, Vector3 newScale)
    {
        Vector3 A = target.transform.localPosition;
        Vector3 B = pivot;
        Helper.DebugObj(pivot, target.transform.parent, col: Color.red);
        Debug.DrawRay(target.transform.parent.transform.position + pivot, Vector3.up * 3, Color.red, 2);

        Vector3 C = A - B; // diff from object pivot to desired pivot/origin
        float RSx = newScale.x / target.transform.localScale.x; // relataive scale factor
        float RSy = newScale.y / target.transform.localScale.y; // relataive scale factor
        float RSz = newScale.z / target.transform.localScale.z; // relataive scale factor

        // calc final position post-scale
        Vector3 FP = B + new Vector3(C.x * RSx, C.y * RSy, C.z * RSz);

        // finally, actually perform the scale/translation
        target.transform.localScale = newScale;
        target.transform.localPosition = FP;
    }

    /// <summary>
    /// Rotate Relative to a point
    /// </summary>
    /// <param name="tForm"></param>
    /// <param name="pivot"></param>
    /// <param name="axis"></param>
    /// <param name="percent"></param>
    public void RotateAround(GameObject tForm, Vector3 pivot, Vector3 axis, float percent)
    {

        float angle = Quaternion.Angle(Quaternion.identity, tForm.transform.localRotation);
        float targetAngle = 90 * (percent);
        float angleToRotate = targetAngle - angle;
        //Debug.Log($"{tForm.name}: diff={angle}, trgt={targetAngle}, rot={angleToRotate}, {percent}%");
        //var temp = tForm.transform.localRotation.eulerAngles;
        pivot = transform.position + transform.right * pivot.x + transform.up * pivot.y + transform.forward * pivot.z;
        tForm.transform.RotateAround(pivot, axis, angleToRotate);
        Debug.DrawRay(pivot, axis, Color.red, 2);
        Helper.DebugObj(pivot, col: Color.red, time: 5);
        Helper.DebugObj(pivot + axis, col: Color.blue, scale: new Vector3(0.1f, 0.1f, 0.1f), time: 5);
        //Debug.Log(temp + " -> " + tForm.transform.localRotation.eulerAngles);
    }
    public void ChangeState(ButtonState btnState, Button source)
    {
        if (btnState == ButtonState.on)
            state = DoorState.opening;
        if (btnState == ButtonState.off)
            state = DoorState.closing;
    }
}