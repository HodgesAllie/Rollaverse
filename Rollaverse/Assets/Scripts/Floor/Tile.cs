using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
[ExecuteInEditMode]
public class Tile : MonoBehaviour
{
    [ReadOnly]
    int xIndex, yIndex;

    [Tooltip("Is top visible?")]
    public bool top = true;
    [Tooltip("Shows sides when top is not visible and the tile in the direction of the side shows top.")]
    public bool sides = true;
    [Tooltip("Shows bottom if top is not true.")]
    public bool bottom = true;

    public GameObject selectorObj;
    public GameObject topObj;
    public GameObject bottomObj;
    public GameObject SideObjs;

    [Tooltip("Side Facing positive X.")]
    public GameObject xSideObj;
    [Tooltip("Side Facing negative X.")]
    public GameObject nxSideObj;
    [Tooltip("Side Facing positive Y.")]
    public GameObject zSideObj;
    [Tooltip("Side Facing negative Y.")]
    public GameObject nzSideObj;

    public Material topMaterial;
    public Material sideMaterial;
    public Material bottomMaterial;

    public void updateObjs()
    {

    }

    /// <summary>
    /// remove all unused gameobjects
    /// </summary>
    public void optimize()
    {
        if (selectorObj != null)
            DestroyImmediate(selectorObj);
        if (!showBottom() && bottomObj != null)
            DestroyImmediate(bottomObj);
        if (!top)
            DestroyImmediate(topObj);
        if (!sides && SideObjs != null)
            DestroyImmediate(SideObjs);

        //Individual Sides
        if (!showSide("x") && xSideObj != null)
            DestroyImmediate(xSideObj);
        if (!showSide("nx") && nxSideObj != null)
            DestroyImmediate(nxSideObj);
        if (!showSide("z") && zSideObj != null)
            DestroyImmediate(zSideObj);
        if (!showSide("nz") && nzSideObj != null)
            DestroyImmediate(nzSideObj);
        DestroyImmediate(this);
    }

    public void setMaterials()
    {

    }
    bool showBottom() => !(!bottom || top);
    bool showSide(string side)
    {
        switch (side)
        {
            case "x":
                break;
            case "nx":
                break;
            case "z":
                break;
            case "nz":
                break;
            default:
                Debug.LogError($"Tile Error {side} is not an option.");
                break;
        }
        return true;

    }

}
