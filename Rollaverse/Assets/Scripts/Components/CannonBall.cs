using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public bool explodeOnImpact = true;
    public bool explodeOnTrigger = false;
    public bool explodeOnCannonBall = true;
    public float range;
    public GameObject particles;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    Vector3 velocity;
    Vector3 angularVelocity;
    public bool isPauseFrame = false;
    void Update()
    {
        if (Vector3.Distance(Vector3.zero, transform.localPosition) >= range)
        {
            Kill();
        }
    }

    /// <summary>
    /// Destroy the cannon ball
    /// </summary>
    public void Kill()
    {
        if (particles != null)
            Instantiate(particles, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() != null)
        {
            other.GetComponent<Player>().Kill();
            Kill();
        }
        if (triggerDecider(other))
            Kill();
    }

    private bool triggerDecider(Collider other)
    {
        bool explode = false;
        if (explodeOnImpact)
        {
            if (!other.isTrigger)
                explode = true;
            if (other.isTrigger && explodeOnTrigger && other.GetComponent<CannonBall>() == null)
                explode = true;

        }
        if (explodeOnCannonBall && other.GetComponent<CannonBall>() != null)
            explode = true;
        if (other.GetComponent<ParticleSystem>() != null || other.gameObject == transform.parent.gameObject)
            explode = false;
        return explode;
    }
}
