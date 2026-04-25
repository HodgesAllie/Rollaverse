using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public class Spikes : MonoBehaviour, IInputable
{
    public bool on = true;

    [Tooltip("0: go up, 1: wait up, 2: go down, 3: wait down")]
    public int startingStep = 0;
    [Tooltip("Time delayed before starting loop")]
    public float startDelay = 0;

    [Tooltip("time to go up")]
    public float upTime = 1;
    [Tooltip("time held at top")]
    public float waitTimeUp = 1;
    [Tooltip("time to go down")]
    public float downTime = 1;
    [Tooltip("time held at bottom")]
    public float waitTimeDown = 1;
    public float buffer = 0.01f;
    public GameObject[] spikes;
    List<Animator> animators = new List<Animator>();

    public float killMinScale = 0.05f;
    int step = 0;
    // Start is called before the first frame update
    void Start()
    {
        foreach (GameObject g in spikes)
        {
            //get Animator refrence
            Animator anim = g.GetComponent<Animator>();
            animators.Add(anim);

            //Set Inital scale
            if (startingStep == 1 || startingStep == 2) //if Starts up;
                g.transform.localScale = Vector3.one;
            else
                g.transform.localScale = Vector3.zero;
        }
        Invoke("startLoop", startDelay);
    }

    /// <summary>
    /// Starts corutine
    /// </summary>
    void startLoop()
    {
        StartCoroutine(loop());
    }

    /// <summary>
    /// loops through each animation phase
    /// </summary>
    /// <returns></returns>
    IEnumerator loop()
    {
        while (true)
        {
            switch (step)
            {
                case 0://going up
                    play(1, 1 / upTime);
                    yield return new WaitForSeconds(upTime + buffer);
                    break;
                case 1://wait at top
                       //play(0);
                       //setScale(1);
                    yield return new WaitForSeconds(waitTimeUp + buffer);
                    break;
                case 2://going down
                    play(-1, 1 / downTime);
                    yield return new WaitForSeconds(downTime + buffer);
                    break;
                case 3://wait at bottom
                       //play(0);
                       //setScale(0);
                    yield return new WaitForSeconds(waitTimeDown + buffer);
                    break;
            }
            step++;
            if (step > 3)
                step = 0;
        }
    }

    void play(int state, float speedMultiplier = 1)
    {
        if (on)
        {
            foreach (Animator anim in animators)
            {
                anim.SetFloat("speedMultiplier", speedMultiplier);
                anim.SetInteger("state", state);//0: stopped, 1: going up, -1: going down
            }
        }
        else
        {
            foreach (Animator anim in animators)
            {
                anim.SetFloat("speedMultiplier", 1 / downTime);
                anim.SetInteger("state", -1);//0: stopped, 1: going up, -1: going down
            }
        }

        
    }
    void setScale(float size)
    {
        foreach (GameObject g in spikes)
        {
            g.transform.localScale = Vector3.one * size;
        }
    }

    public void OntriggerEnterAux(Collider other)
    {
        if (other.gameObject == Player.Instance.gameObject && spikes[0].transform.localScale.x >= killMinScale)
        {
            Player.Instance.Kill();
        }
    }
    public void ChangeState(ButtonState btnState, Button source)
    {
        on = btnState == ButtonState.on;
    }
}
