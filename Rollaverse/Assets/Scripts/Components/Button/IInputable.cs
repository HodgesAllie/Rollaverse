using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Objects that can have an input from buttons
/// </summary>
public interface IInputable
{
    void ChangeState(ButtonState btnState, Button source);
}
