using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class TileOld : MonoBehaviour
{
    public bool top = true;
    public bool sideX = false;
    public bool sideNX = false;
    public bool sideZ = false;
    public bool sideNZ = false;
    public bool bottom = false;
    public bool decour = true;

    /*
    public bool doUpdateTile;
    public bool top = true;
    public bool sides = false;
    public bool bottom = false;
    public bool decour = true;
    */
    //public int layer = 0;
    [Header("Obj components")]
    public GameObject tileTop;
    public GameObject tileSides;
    public GameObject tileBottom;
    public GameObject tileDecour;
    

    /*
    public void setVisible(int layer, bool visible)
    {
        if(this.layer == layer)
        {
            tileTop.GetComponent<Renderer>().enabled = visible;
            tileSides.GetComponent<Renderer>().enabled = visible;
            tileBottom.GetComponent<Renderer>().enabled = visible;
            tileDecour.GetComponent<Renderer>().enabled = visible;
        }
    }
    */
    private void Start()
    {
        
    }
    void Update()
    {
        /*
        if (doUpdateTile)
        {
            updateTile();
        }
        */
    }

    /*
    public void updateTile()
    {
        tileTop.SetActive(top);
        tileSides.SetActive(sides);
        tileBottom.SetActive(bottom);
        tileDecour.SetActive(decour);
    }
    public void destroyHidden()
    {

    }
    */
}


