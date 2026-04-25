using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CanEditMultipleObjects]
[CustomEditor(typeof(TileOld))]
public class TileEditorOld : Editor
{


    public override void OnInspectorGUI()
    {
        TileOld tile = (TileOld)target;
        Color t = Color.green;
        Color f = Color.grey;
        GUILayout.BeginHorizontal();
        btn(ref tile.top, "Top", t, f);
        btn(ref tile.bottom, "Bottom", t, f);
        btn(ref tile.decour, "Decour", t, f);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Sides: ");
        btn(ref tile.sideX, "  X ", t, f);
        btn(ref tile.sideNX, " -X ", t, f);
        btn(ref tile.sideZ, "  Z ", t, f);
        btn(ref tile.sideNZ, " -Z ", t, f);
        GUILayout.EndHorizontal();
        updateTile();
        base.OnInspectorGUI();
    }

    public void btn(ref bool input, string text, Color trueColor, Color falseColor)
    {
        Color c = GUI.backgroundColor;
        GUI.backgroundColor = input ? trueColor : falseColor;

        if (GUILayout.Button(text))
            input = !input;

        GUI.backgroundColor = c;
    }
    public void updateTile()
    {
        Transform t = ((TileOld)target).transform;
        List<Transform> children = new List<Transform>();
        foreach (Transform child in t)
        {
            children.Add(child);
        }
        List<Transform> Sides = new List<Transform>();
        foreach (Transform child in children[1])
        {
            Sides.Add(child);
        }
        TileOld tile = (TileOld)target;
        children[0].gameObject.GetComponent<Renderer>().enabled = tile.top;
        children[2].gameObject.GetComponent<Renderer>().enabled = tile.bottom;
        Sides[0].gameObject.GetComponent<Renderer>().enabled = tile.sideX;
        Sides[1].gameObject.GetComponent<Renderer>().enabled = tile.sideNX;
        Sides[2].gameObject.GetComponent<Renderer>().enabled = tile.sideZ;
        Sides[3].gameObject.GetComponent<Renderer>().enabled = tile.sideNZ;
        Debug.Log(Sides.Count);
    }
}
