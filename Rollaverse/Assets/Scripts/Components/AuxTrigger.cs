using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Class used when game components need an additional trigger
/// </summary>
public class AuxTrigger : MonoBehaviour
{
    public UnityTriggerEvent triggerEnter;
    public UnityTriggerEvent triggerExit;
    public UnityTriggerEvent triggerStay;
    void OnTriggerEnter(Collider other)
    {
        if (triggerEnter != null)
            triggerEnter.Invoke(other);

    }
    void OnTriggerExit(Collider other)
    {
        if (triggerExit != null)
            triggerExit.Invoke(other);
    }
    void OnTriggerStay(Collider other)
    {
        if (triggerStay != null)
            triggerStay.Invoke(other);
    }
}
[System.Serializable]
public class UnityTriggerEvent : UnityEvent<Collider> { }

