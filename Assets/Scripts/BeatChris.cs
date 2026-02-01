using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SonicBloom.Koreo;

public class BeatChris : MonoBehaviour
{
    // Declaring variables
    [EventID]
    public string openWindowChris;
    [EventID]
    public string closeWindowChris;

    [EventID]
    public string onBeatChris;

    public bool isChrisOpen = false;
    public int chrisGood = 0;
    public int chrisStupid = 0;

    public Animator animator;
    public Animation pulse2;


    // Registering the Koreographer Events
    void Awake()
    {
        Koreographer.Instance.RegisterForEvents(openWindowChris, OnTingOpenTrigger);
        Koreographer.Instance.RegisterForEvents(closeWindowChris, OnTingCloseTrigger);
        Koreographer.Instance.RegisterForEvents(onBeatChris, OnBeatTrigger);
    }

    private void OnBeatTrigger(KoreographyEvent evt)
    {
        pulse2.Play();
    }

    // On Event Trigger, Toggle the Bool
    void OnTingOpenTrigger(KoreographyEvent evt)
    {
        isChrisOpen = true;
    }
    void OnTingCloseTrigger(KoreographyEvent evt)
    {
        isChrisOpen = false;
    }


    // Test the Rhythm
    void Update()
    {
        if (Input.GetKeyDown("b"))
        {
            if (isChrisOpen == true)
            {
                chrisGood++;
                print("Good" + chrisGood);
            }

            if (isChrisOpen == false)
            {
                chrisStupid++;
                print("Stupid" + chrisStupid);
            }
        }
    }
}
