using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// sets a maximum velocity for a rigidbody
/// </summary>
public class MaxSpeed : MonoBehaviour
{
    public float maxSpeed;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);
    }
}
