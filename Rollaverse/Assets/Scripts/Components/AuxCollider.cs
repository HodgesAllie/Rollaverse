using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Class used when game components need an additional collider
/// </summary>
public class AuxCollider : MonoBehaviour
{
    public UnityCollisionEvent collisionEnter;
    public UnityCollisionEvent collisionExit;
    public UnityCollisionEvent collisionStay;
    void OnCollisionEnter(Collision collision)
    {
        if (collisionEnter != null)
            collisionEnter.Invoke(collision);

    }
    void OnCollisionExit(Collision collision)
    {
        if (collisionExit != null)
            collisionExit.Invoke(collision);
    }
    void OnCollisionStay(Collision collision)
    {
        if (collisionStay != null)
            collisionStay.Invoke(collision);
    }
}
[System.Serializable]
public class UnityCollisionEvent : UnityEvent<Collision> { }