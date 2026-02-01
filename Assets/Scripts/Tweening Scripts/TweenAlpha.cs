using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;
using TMPro;

public class TweenAlpha : MonoBehaviour {

	public CanvasGroup canvasGroup;
	public Image image;
    public Text text;
    public TextMeshProUGUI textMeshProUGUI;

    public bool fadeInOnEnable = true;
	public float fromAlpha = 0f;
	public float toAlpha = 1f;

	public float tweenTime;
	public float delayTime = 0f;

    public Ease easeType = Ease.Linear;

	public bool pingPong = false;

    public float fadeOutTime = 0.15f;
    public bool disableOnFadeOut = false;

    private bool tempInteractableState;
    private bool tempRaycastState;
    private bool fadingOut = false;

    [Space]
    public bool disableInteractableOnFade = true;

    void OnEnable()
    {
        if (fadeInOnEnable)
            TweenFadeIn();
    }

	void OnDisable()
	{
        if (canvasGroup != null)
        {
            if (disableInteractableOnFade)
            {
                canvasGroup.interactable = tempInteractableState;
                canvasGroup.blocksRaycasts = tempRaycastState;
            }
                
            canvasGroup.DOKill();
        }
          
        if (image != null)
            image.DOKill();

        fadingOut = false;
    }

    public void TweenFadeIn()
    {
        fadingOut = false;

        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.alpha = fromAlpha;
            canvasGroup.DOFade(toAlpha, tweenTime).SetDelay(delayTime).SetEase(easeType).OnComplete(FadeInCompleted);

            if (disableInteractableOnFade)
            {
                tempInteractableState = canvasGroup.interactable;
                tempRaycastState = canvasGroup.blocksRaycasts;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
      
        }
        if (image != null)
        {
            image.DOKill();
            image.color = new Color(image.color.r, image.color.g, image.color.b, fromAlpha);
            image.DOFade(toAlpha, tweenTime).SetDelay(delayTime).SetEase(easeType);
        }
        if (text != null)
        {
            text.DOKill();
            text.color = new Color(text.color.r, text.color.g, text.color.b, fromAlpha);
            text.DOFade(toAlpha, tweenTime).SetDelay(delayTime).SetEase(easeType);
        }
        if (textMeshProUGUI != null)
        {
            textMeshProUGUI.DOKill();
            textMeshProUGUI.color = new Color(textMeshProUGUI.color.r, textMeshProUGUI.color.g, textMeshProUGUI.color.b, fromAlpha);
            textMeshProUGUI.DOFade(toAlpha, tweenTime).SetDelay(delayTime).SetEase(easeType);
        }

    }

    void FadeInCompleted()
    {
        if (canvasGroup != null)
        {
            if (disableInteractableOnFade)
            {
                canvasGroup.interactable = tempInteractableState;
                canvasGroup.blocksRaycasts = tempRaycastState;
            }
                
        }
    }


    public void TweenFadeOut()
	{
        if (fadingOut)
            return;

        fadingOut = true;

		if (canvasGroup != null) {
            canvasGroup.DOFade(0f, fadeOutTime).SetEase(easeType).OnComplete(FadeOutCompleted);
        }
		if (image != null) {
            image.DOFade(0f, fadeOutTime).SetEase(easeType).OnComplete(FadeOutCompleted);
        }
        if (text != null)
        {
            text.DOFade(0f, fadeOutTime).SetEase(easeType).OnComplete(FadeOutCompleted);
        }
        if (textMeshProUGUI != null)
        {
            textMeshProUGUI.DOFade(0f, fadeOutTime).SetEase(easeType).OnComplete(FadeOutCompleted);
        }
    }

    void FadeOutCompleted()
    {
        if (disableOnFadeOut)
            this.gameObject.SetActive(false);
    }

}
