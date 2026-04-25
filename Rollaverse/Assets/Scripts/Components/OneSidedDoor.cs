using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class OneSidedDoor : MonoBehaviour, IInputable
{
    public bool allowObjs = true;
    public bool switchEnterExit = false;
    public bool canPass = true;
    [Header("GameObjects")]
    public GameObject enter;
    public GameObject exitTrigger;
    public GameObject exitCollider;


    private Vector3 enterPos;
    private Vector3 exitPos;
    void Start()
    {
        enterPos = enter.transform.localPosition;
        exitPos = exitCollider.transform.localPosition;
        setSides();
        enter.GetComponent<Collider>().isTrigger = canPass;
    }

    /// <summary>
    /// Sets IgnoreCollision to true for objects that are about to enter door.
    /// OnTriggerEnter for enter gameobject
    /// </summary>
    /// <param name="other">Other collider</param>
    public void doorEnter(Collider other)
    {
        if ((allowObjs && other.tag == "PhysicObject") || other.GetComponent<Player>())
        {
            if (correctSide(other.transform.position))
            {
                Physics.IgnoreCollision(exitCollider.GetComponent<Collider>(), other, true);
            }

        }
    }

    /// <summary>
    /// Sets IgnoreCollision to false for objects that have left door.
    /// OnTriggerExit for exitTrigger gameobject
    /// </summary>
    /// <param name="other">Other collider</param>
    public void doorExit(Collider other)
    {
        if ((allowObjs && other.tag == "PhysicObject") || other.GetComponent<Player>())
        {
            if (!correctSide(other.transform.position))
            {
                Physics.IgnoreCollision(exitCollider.GetComponent<Collider>(), other, false);
            }
        }
    }

    /// <summary>
    /// Runs if player leaves door without colliding with exitTrigger gameobject
    /// OnTriggerExit for Enter Gameobject
    /// </summary>
    public void ReverseFromDoor(Collider other)
    {
        if ((allowObjs && other.tag == "PhysicObject") || other.GetComponent<Player>())
        {
            if (correctSide(other.transform.position))
            {
                Physics.IgnoreCollision(exitCollider.GetComponent<Collider>(), other, false);
            }
        }
    }

    /// <summary>
    /// Flips enter and exit side
    /// </summary>
    void setSides()
    {
        enter.transform.localPosition = switchEnterExit ? exitPos : enterPos;
        exitCollider.transform.localPosition = switchEnterExit ? enterPos : exitPos;
        exitTrigger.transform.localPosition = switchEnterExit ? enterPos : exitPos;
    }

    public void ChangeState(ButtonState btnState, Button source)
    {
        canPass = btnState != ButtonState.off;
        enter.GetComponent<Collider>().isTrigger = canPass;
    }

    /// <summary>
    /// Checks if object is on the enter side of the door
    /// </summary>
    /// <param name="otherPos">other.transform.position</param>
    /// <returns></returns>
    public bool correctSide(Vector3 otherPos)
    {
        Vector3 relPos = transform.InverseTransformPoint(otherPos);
        Vector3 compPoint = enter.transform.localPosition;
        return switchEnterExit ? relPos.z > compPoint.z : relPos.z < compPoint.z;
    }
}
