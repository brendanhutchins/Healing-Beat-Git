using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TweenSize : MonoBehaviour
{
    [SerializeField] private Image imageToChange;
    
    [SerializeField] private Vector3 unHighlightedSize;
    [SerializeField] private Vector3 highlightedSize;

    [SerializeField] private float duration;
    
    [SerializeField] private Color colorToFadeTo;
    [SerializeField] private bool unHighlightOnEnable;

    private bool isHighlighting;

    private void Start()
    {
        if (unHighlightOnEnable)
        {
            UnHighlightImage();
        }
    }
    
    public void HighlightImage()
    {
        imageToChange.transform.DOScale(highlightedSize, duration);
        StartCoroutine(ChangeColor(Color.white, duration));
    }

    public void UnHighlightImage()
    {
        imageToChange.transform.DOScale(unHighlightedSize, duration);
        StartCoroutine(ChangeColor(colorToFadeTo, duration));
    }

    IEnumerator ChangeColor(Color colorToChangeTo, float time)
    {
        var currentColor = imageToChange.color;
        var t = 0f;
        while (t < 1)
        {
            t += Time.deltaTime / time;
            imageToChange.color = Color.Lerp(currentColor, colorToChangeTo, t);
            yield return null;
        }
    }
}
