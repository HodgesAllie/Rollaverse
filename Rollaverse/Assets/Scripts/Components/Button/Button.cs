using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The Base Class For all components that have an output
/// </summary>
public abstract class Button : MonoBehaviour
{
    public bool triggerButton = false;
    public bool debugging = true;
    public ButtonState btnState; //{ get; private set; } //settable only for debugging purposes in unity
    public List<GameObject> outputGameObjs = new List<GameObject>();
    public List<IInputable> outputs = new List<IInputable>();

    /// <summary>
    /// Overridden by subclass if needed to add to the Start function
    /// </summary>
    public virtual void start() { }
    void Start()
    {
        setOutputs();
        updateStates();
        start();
    }

    /// <summary>
    /// Overridden by subclass if needed to add to the Update function
    /// </summary>
    public virtual void update() { }
    void Update()
    {
        if(debugging)
            drawDebugLines();
        if (triggerButton)
        {
            triggerButton = false;
            onSetState();
            updateStates();
        }
    }

    /// <summary>
    /// Send signal to each IInputable to update
    /// </summary>
    public void updateStates()
    {
        foreach(IInputable i in outputs)
        {
            i.ChangeState(btnState, this);
        }
    }

    /// <summary>
    /// Overridable function for subclasses, runs when btnState is changed
    /// </summary>
    protected virtual void onSetState() { }
    public void setState(ButtonState btnState)
    {
        this.btnState = btnState;
        onSetState();
        updateStates();
    }

    /// <summary>
    /// converts inputted array of gameobjects to an array of IInputable (cuz unity can't pass an array of an interface)
    /// </summary>
    private void setOutputs()
    {
        List<GameObject> gObjs = new List<GameObject>();
        foreach(GameObject g in outputGameObjs)
        {
            if (g != null)
                gObjs.Add(g);
        }
        //Debug.Log("Start");
        foreach(GameObject obj in gObjs)
        {
            //Debug.Log($"----{obj.name}----");
            Component[] comps = obj.GetComponents(typeof(IInputable));
            foreach (Component c in comps)
            {
                //Debug.Log(c.name);
                outputs.Add((IInputable)c);
            }
        }
    }

    /// <summary>
    /// draws a ray from button to each IInputable object in outputs
    /// </summary>
    private void drawDebugLines()
    {
        foreach (IInputable o in outputs)
        {
            Debug.DrawLine(transform.position,((Component)o).transform.position, btnState == ButtonState.on ? Color.blue : Color.red);
        }
    }
}

public enum ButtonState
{
    disabled,
    on, off, //standard buttons
}