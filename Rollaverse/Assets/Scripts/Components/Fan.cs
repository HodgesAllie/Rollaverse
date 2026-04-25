using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Fan : MonoBehaviour, IInputable
{
    public bool isOn = true;
    public float onForce = 20;
    public float offForce = 0;
    public bool isUnpassable = true;
    public bool pushObjs = true;

    [Header("ParticleSystem")]
    public int onRateOverTime = 10;
    public float onStartSpeed = 2.5f;
    public float offRateOverTime = 0;
    public float offStartSpeed = 0;

    [Header("GameObjects")]
    public GameObject barrier;
    public GameObject barrierCollider;
    public GameObject airParticles;
    public GameObject blades;
    public GameObject pushTriggerPivot;

    void Start()
    {
        setAnim();
        barrierCollider.GetComponent<Collider>().isTrigger = !isUnpassable;
    }


    public void ChangeState(ButtonState btnState, Button source)
    {
        isOn = btnState == ButtonState.on;
        barrierCollider.GetComponent<Collider>().isTrigger = !isUnpassable;
        setAnim();
    }

    /// <summary>
    /// Toggle for blade and particle animation
    /// </summary>
    public void setAnim()
    {
        blades.GetComponent<Animator>().enabled = isOn;
        ParticleSystem.MainModule pMain = airParticles.GetComponent<ParticleSystem>().main;
        ParticleSystem.EmissionModule pEmm = airParticles.GetComponent<ParticleSystem>().emission;
        pEmm.rateOverTime = isOn ? onRateOverTime : offRateOverTime;
        float speed = isOn ? onStartSpeed : offStartSpeed;
        pMain.startSpeed = speed;
        pMain.startLifetime = (speed != 0) ? pushTriggerPivot.transform.localScale.z / speed : 0;
    }

    //Aux Trigger Events

    /// <summary>
    /// Pushes Physic Objects inside the trigger
    /// </summary>
    /// <param name="other"></param>
    public void pushTrigger(Collider other)
    {
        if ((pushObjs && other.tag == "PhysicObject") || other.GetComponent<Player>())
        {
            other.GetComponent<Rigidbody>().AddForce(transform.forward * (isOn ? onForce : offForce));
        }
    }
}
