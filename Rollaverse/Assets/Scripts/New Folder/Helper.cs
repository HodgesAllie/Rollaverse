using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public class Helper : MonoBehaviour
{
    static bool debugMode = false;
    static bool debugLogMode = false;
    public static async void DebugObj(Vector3 pos, Transform parent = null,
        PrimitiveType type = PrimitiveType.Sphere, Color? col = null, Vector3? scale = null, float time = 2, bool msg = true)
    {
        if (!debugMode)
            return;
        if (msg && debugLogMode)
        {
            Debug.Log($"Creating Obj at {pos}");
        }
        GameObject g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        if (parent != null)
            g.transform.parent = parent;
        g.transform.localPosition = pos;
        if (col != null)
            g.transform.GetComponent<Renderer>().material.color = (Color)col;
        if (scale == null)
            scale = new Vector3(.3f, .3f, .3f);
        g.transform.localScale = (Vector3)scale;
        if (!(time < 0))
        {
            await Task.Delay(TimeSpan.FromSeconds(time));
            Destroy(g);
        }

    }
}