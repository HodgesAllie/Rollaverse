using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class Floor : MonoBehaviour
{
    public bool doGenerateFloor = false;
    public bool doDeleteChildren = false;
    public int x = 12;
    public int y = 12;
    public int z = 1;
    public int deltaZ = 3;

    //public LevelController levelCtrl;
    public GameObject TilePrefab;

    public List<TileOld> tiles = new List<TileOld>();
    public int layers = 0;



    void Update()
    {
        if (doGenerateFloor)
        {
            doGenerateFloor = false;
            generateFloor(x, y, z);
        }
        if (doDeleteChildren)
        {
            doDeleteChildren = false;
            deleteChildren();
        }
    }

    private void deleteChildren()
    {
        List<Transform> children = new List<Transform>();
        foreach (Transform child in transform)
        {
            children.Add(child);
        }
        foreach (Transform child in children)
        {
            //levelCtrl.setVisible -= child.GetComponent<Tile>().setVisible;
            DestroyImmediate(child.gameObject);
        }
    }

    //edit mode
    void generateFloor(int x, int y, int z)
    {
        List<Transform> children = new List<Transform>();
        foreach (Transform child in transform)
        {
            children.Add(child);
        }
        foreach (Transform child in children)
        {
            //levelCtrl.setVisible -= child.GetComponent<Tile>().setVisible;
            DestroyImmediate(child.gameObject);
        }
        for (int i = 0; i < x; i++)
        {
            for (int j = 0; j < y; j++)
            {
                for (int k = 0; k < z; k++)
                {
                    GameObject g = Instantiate(TilePrefab);
                    g.transform.parent = transform;
                    g.transform.position = new Vector3(i + .5f, k * deltaZ, j + .5f);
                    g.name = $"Tile ({x}, {y}, {z})";
                    TileOld t = g.GetComponent<TileOld>();
                    //t.layer = k;
                    //levelCtrl.setVisible += t.setVisible;
                    tiles.Add(t);
                }
            }
        }
    }
}
