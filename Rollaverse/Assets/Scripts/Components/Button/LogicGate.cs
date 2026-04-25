using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// takes multiple inputs and returns one output;
/// </summary>
public class LogicGate : Button, IInputable
{
    public LogicGateType type;

    [HideInInspector]
    public List<Button> inputs = new List<Button>();

    public void ChangeState(ButtonState btnState, Button source)
    {
        if (!inputs.Contains(source))
        {
            inputs.Add(source);

        }
        setState(getLogicState());
        updateStates();
    }

    public ButtonState getLogicState()
    {
        switch (type)
        {
            case LogicGateType.and:
                int i = 0;
                foreach (Button b in inputs)
                {
                    if (b.btnState == ButtonState.on)
                        i++;

                }
                if (i == inputs.Count)
                    return ButtonState.on;
                else
                    return ButtonState.off;
            case LogicGateType.or:
                foreach (Button b in inputs)
                {
                    if (b.btnState == ButtonState.on)
                        return ButtonState.on;

                }
                return ButtonState.off;

            case LogicGateType.not://Single input
                Button btn = inputs[0];
                if (btn != null)
                {
                    if (btn.btnState == ButtonState.on)
                        return ButtonState.off;
                    else if (btn.btnState == ButtonState.off)
                        return ButtonState.on;
                    else
                        return ButtonState.off;
                }
                else
                    return ButtonState.off;
            default:
                return ButtonState.off;
        }

    }


}
public enum LogicGateType
{
    and,
    or,
    not
}