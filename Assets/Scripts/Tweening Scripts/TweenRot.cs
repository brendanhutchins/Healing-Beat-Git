using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TweenRot : MonoBehaviour
{
    [SerializeField] private Vector3 rotateTo;
    [SerializeField] private float duration;
    
    public void Rotate()
    {
        transform.DORotate(rotateTo, duration, RotateMode.LocalAxisAdd);
    }
}
