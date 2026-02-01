using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using SonicBloom.Koreo;

public class BeatScript : MonoBehaviour
{
    // Declaring variables
    [EventID] public string openWindowTing;
    
    [EventID] public string closeWindowTing;

    [EventID] public string onBeatTing;

    [EventID] public string beatScore;

    [EventID] public string openWindowHeal;
    [EventID] public string closedWindowHeal;

    public bool isTingOpen = false;
    //public int tingGood = 0;
    //public int tingStupid = 0;

    public bool isStrumWindowOpen = false;

    private KoreographyEvent ScoreAmount;
    private int _score;

    // Registering the Koreographer Events
    void Awake()
    {
        Koreographer.Instance.RegisterForEvents(openWindowTing, OnTingOpenTrigger);
        Koreographer.Instance.RegisterForEvents(closeWindowTing, OnTingCloseTrigger);
        //Koreographer.Instance.RegisterForEvents(onBeatTing, OnBeatTrigger);
        Koreographer.Instance.RegisterForEventsWithTime(beatScore, BeatScore);
        
        Koreographer.Instance.RegisterForEvents(openWindowHeal, OpenHealTrigger);
        Koreographer.Instance.RegisterForEvents(closedWindowHeal, ClosedHealTrigger);
    }
    
    void OnDestroy()
    {
        // Sometimes the Koreographer Instance gets cleaned up before hand.
        //  No need to worry in that case.
        if (Koreographer.Instance != null)
        {
            Koreographer.Instance.UnregisterForAllEvents(this);
        }
    }

    private void BeatScore(KoreographyEvent evt, int sampleTime, int sampleDelta, DeltaSlice deltaSlice)
    {
        // Verify if we have Text in the payload
        if (evt.HasIntPayload())
        {
            // Set the score if we have a score event
            if (ScoreAmount == null || 
                (evt != ScoreAmount && evt.StartSample > ScoreAmount.StartSample))
            {
                ScoreAmount = evt;
                
                // Change score amount here
                _score = ScoreAmount.GetIntValue();
                GameManager.Instance.TempScore = _score;
            }

            // Clear out the score if our event ended this musical frame
            if (ScoreAmount.EndSample < sampleTime)
            {
                // Remove so that the timing logic works when the audio loops
                ScoreAmount = null;
                _score = 0;
            }
        }
    }

    // On Event Trigger, Toggle the Bool
    void OnTingOpenTrigger(KoreographyEvent evt)
    {
        isTingOpen = true;
    }
    void OnTingCloseTrigger(KoreographyEvent evt)
    {
        isTingOpen = false;
    }

    void OpenHealTrigger(KoreographyEvent evt)
    {
        isStrumWindowOpen = true;
    }

    void ClosedHealTrigger(KoreographyEvent evt)
    {
        isStrumWindowOpen = false;
    }


    // Test the Rhythm
    // void Update()
    // {
    //     if (Input.GetKeyDown("b"))
    //     {
    //         if (isTingOpen == true)
    //         {
    //             tingGood++;
    //             print("Good" + tingGood);
    //         }
    //
    //         if (isTingOpen == false)
    //         {
    //             tingStupid++;
    //             print("Stupid" + tingStupid);
    //         }
    //     }
    // }
}
