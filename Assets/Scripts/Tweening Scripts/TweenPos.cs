using UnityEngine;
using DG.Tweening;

public class TweenPos : MonoBehaviour {

	public bool tweenOnEnable = true;

    public enum Space { RectT, Local, World };
    public Space space = Space.RectT;

    public enum TweenDirection { X_Axis, Y_Axis, Z_Axis };
    public TweenDirection tweenDirection;

	public enum TweenTypes { MoveTo, MoveFrom };
	public TweenTypes tweenType;

	public Ease easeType = Ease.OutCubic;

	public float amount;	//set in inspector
	public float tweenTime;
	public float delayTime;

	public bool pingPong;

	public Ease easeBackType = Ease.InCubic;
	public float tweenBackTime;

	public bool disableOnTweenBack;
    public GameObject disableObject;

    private RectTransform rectT;
    private Vector2 originAnchorPos;
    private Vector3 originPos;

    private bool isReady = false;

    private void Awake()
    {
        if (space == Space.RectT)
        {
            rectT = this.GetComponent<RectTransform>();
            originAnchorPos = rectT.anchoredPosition;
        }
        else if (space == Space.Local)
        {
            originPos = this.transform.localPosition;
        }
        else if (space == Space.World)
        {
            originPos = this.transform.position;
        }

        isReady = true;
    }

    public void Reset()
    {
        if (!isReady)
            return;

        if (space == Space.RectT)
        {
            this.GetComponent<RectTransform>().anchoredPosition = originAnchorPos;
        }
    }

    void OnEnable()
	{
        if (tweenOnEnable)
            TweenToPos();
	}

	public void TweenToPos()
	{
        TweenParams tParams = new TweenParams().SetDelay(delayTime).SetEase(easeType);
        if (pingPong)
            tParams.SetLoops(-1, LoopType.Yoyo);


        if (space == Space.RectT)
        {
            rectT.anchoredPosition = originAnchorPos;
        }
        else if (space == Space.Local)
        {
            this.transform.localPosition = originPos;
        }
        else if (space == Space.World)
        {
            this.transform.position = originPos;
        }


        if (tweenDirection == TweenDirection.X_Axis)
        {
            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosX(originAnchorPos.x + amount, tweenTime).SetAs(tParams);
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveX(originPos.x + amount, tweenTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveX(originPos.x + amount, tweenTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosX(amount, tweenTime).SetAs(tParams).From();
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveX(amount, tweenTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveX(amount, tweenTime).SetAs(tParams).From();
                }
            }
                
        }
        else if (tweenDirection == TweenDirection.Y_Axis)
        {

            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosY(originAnchorPos.y + amount, tweenTime).SetAs(tParams);
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveY(originPos.y + amount, tweenTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveY(originPos.y + amount, tweenTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosY(amount, tweenTime).SetAs(tParams).From();
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveY(amount, tweenTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveY(amount, tweenTime).SetAs(tParams).From();
                }
            }
        }
        else if (tweenDirection == TweenDirection.Z_Axis)
        {

            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.Local)
                {
                    this.transform.DOLocalMoveZ(originPos.z + amount, tweenTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveZ(originPos.z + amount, tweenTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.Local)
                {
                    this.transform.DOLocalMoveZ(amount, tweenTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveZ(amount, tweenTime).SetAs(tParams).From();
                }
            }
        }
    }

	public void BackToPreTweenPos()
	{
        TweenParams tParams = new TweenParams().SetEase(easeType);
        if (disableOnTweenBack)
            tParams.OnComplete(DisableGameObject);

        if (tweenDirection == TweenDirection.X_Axis)
        {
            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosX(originAnchorPos.x, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveX(originPos.x, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveX(originPos.x, tweenBackTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosX(amount, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveX(amount, tweenBackTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveX(amount, tweenBackTime).SetAs(tParams).From();
                }
            }

        }
        else if (tweenDirection == TweenDirection.Y_Axis)
        {
            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosY(originAnchorPos.y, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveY(originPos.y, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveY(originPos.y, tweenBackTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.RectT)
                {
                    rectT.DOAnchorPosY(amount, tweenBackTime).SetAs(tParams).From();
                }
                else if (space == Space.Local)
                {
                    this.transform.DOLocalMoveY(amount, tweenBackTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveY(amount, tweenBackTime).SetAs(tParams).From();
                }
            }
        }
        else if (tweenDirection == TweenDirection.Z_Axis)
        {
            if (tweenType == TweenTypes.MoveTo)
            {
                if (space == Space.Local)
                {
                    this.transform.DOLocalMoveZ(originPos.y, tweenBackTime).SetAs(tParams);
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveZ(originPos.y, tweenBackTime).SetAs(tParams);
                }
            }
            else if (tweenType == TweenTypes.MoveFrom)
            {
                if (space == Space.Local)
                {
                    this.transform.DOLocalMoveZ(amount, tweenBackTime).SetAs(tParams).From();
                }
                else if (space == Space.World)
                {
                    this.transform.DOMoveZ(amount, tweenBackTime).SetAs(tParams).From();
                }
            }
        }

    }

	void DisableGameObject()
	{
        if (disableObject == null)
            this.gameObject.SetActive(false);
        else
            disableObject.SetActive(false);
	}

	void OnDisable()
	{
        rectT.DOKill();
    }

	void OnDestroy()
	{
        rectT.DOKill();
    }
}
