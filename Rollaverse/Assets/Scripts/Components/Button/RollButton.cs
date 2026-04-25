using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Derives from Button. Button player rolls onto
/// </summary>
[SelectionBase]
public class RollButton : Button
{
    Color onCol;
    Color offCol = Color.grey;

    [Header("GameOBjects")]
    public GameObject buttonObj;
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() != null)
        {
            if (btnState == ButtonState.on)
                setState(ButtonState.off);
            else if (btnState == ButtonState.off)
                setState(ButtonState.on);
        }
    }

    public override void start()
    {
        onCol = buttonObj.GetComponent<Renderer>().material.color;
        onSetState();
    }
    protected override void onSetState()
    {
        buttonObj.GetComponent<Renderer>().material.color = getColor();
    }

    private Color getColor()
    {
        switch (btnState)
        {
            case ButtonState.disabled:
                return Color.black;
            case ButtonState.on:
                return onCol;
            case ButtonState.off:
                return Color.grey;
            default:
                return Color.white;
        }
    }
}