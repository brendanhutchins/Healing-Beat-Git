using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SonicBloom.Koreo;
using DG.Tweening;


public class TweenBeat : MonoBehaviour
{
    [EventID]
    public string onBeatTween;
    [SerializeField] private Transform dancer;
    [SerializeField] private float timing = 2;
    [SerializeField] private float scale = 1.5f;
    private int beatCount = 0;

    private void Start()
    {
        Koreographer.Instance.RegisterForEvents(onBeatTween, OnBeatTrigger);

    }

    private void OnBeatTrigger(KoreographyEvent evt)
    {
        dancer.transform.DOPunchScale(new Vector3 (1, 1, 1) * scale, timing * .05f, 0, 0);
        print("beat" + beatCount);
        beatCount++;
    
    }

}
