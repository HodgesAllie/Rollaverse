using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Decompose : MonoBehaviour
{

    public bool decompose = true;
    public int time = 3;
    // Start is called before the first frame update
    void Start()
    {
        if (decompose && time >= 0) 
            Invoke("destroy", time);
    }
    void destroy()
    {
        Destroy(gameObject);
    }
}
