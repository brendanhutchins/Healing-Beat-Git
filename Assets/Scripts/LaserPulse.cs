using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SonicBloom.Koreo;
using DG.Tweening;

public class LaserPulse : MonoBehaviour
{
    [EventID] public string onBeatLaser;
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private float timing = 2;
    
    private int beatCount = 0;
    
    private void Start()
    {
        Koreographer.Instance.RegisterForEvents(onBeatLaser, OnBeatTrigger);
    }
    
    private void OnBeatTrigger(KoreographyEvent evt)
    {
        laserLine.DOColor(new Color2(Color.yellow, Color.yellow), new Color2(Color.red, Color.red), 1 * timing);

        //print("beat" + beatCount);
        beatCount++;
    }

}

