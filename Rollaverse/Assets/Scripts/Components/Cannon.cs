using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Cannon : MonoBehaviour, IInputable
{
    public bool on = true;
    public float startDelay = 0;// (Seconds)
    public float rate = 1;
    public float speed = 1;
    public float range = 30;
    public bool explodeOnImpact;
    public bool explodeOnTrigger;
    public bool explodeOnCannonBall;

    public GameObject cannonBall;

    void Start()
    {
        InvokeRepeating("Fire", startDelay, rate);
    }


    void Fire()
    {
        if (on)
        {
            GameObject cb = Instantiate(cannonBall, transform);
            CannonBall cbScript = cb.GetComponent<CannonBall>();
            cbScript.range = range;
            cbScript.explodeOnImpact = explodeOnImpact;
            cb.GetComponent<Rigidbody>().AddForce(transform.forward * speed, ForceMode.VelocityChange);
        }
    }
    public void ChangeState(ButtonState btnState, Button source)
    {
        on = btnState == ButtonState.on;
    }
}
