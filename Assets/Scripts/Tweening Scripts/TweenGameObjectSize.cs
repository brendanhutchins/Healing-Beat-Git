using System.Collections;
using System.Collections.Generic;
using SonicBloom.Koreo;
using UnityEngine;
using DG.Tweening;

public class TweenGameObjectSize : MonoBehaviour
{
    [EventID] public string onBeatHit;
    public Vector3 scaleValue;
    [Range(0.0f, 2.0f)] 
    public float duration;
    public int vibrato = 10;
    [Range(0.0f, 1.0f)] 
    public float elasticity = 1.0f;

    void Start()
    {
        Koreographer.Instance.RegisterForEvents(onBeatHit, OnBeatHit);
    }

    void OnBeatHit(KoreographyEvent evt)
    {
        this.gameObject.transform.DOPunchScale(scaleValue, duration, vibrato, elasticity);
    }
    
}
