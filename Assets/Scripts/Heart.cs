using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SonicBloom.Koreo;
using UnityEngine;

public class Heart : MonoBehaviour
{
    [EventID] [SerializeField] private string onHealBeat;
    [EventID] [SerializeField] protected string shootingBeat;
    [SerializeField] private Healer healer;
    [SerializeField] private AudioManager _audioManager;
    public float healRate = 5.0f;
    
    public bool canHeal;
    public bool isHealing;
    public bool isHealed;
    public HeartLaser sentOutLaser;
    public float speed = 0.5f;
    public float distanceToTravel = 1.32f;
    public float healAmt;
    
    [SerializeField] protected float timing = 0.5f;
    
    protected float _t = 0.0f;
    protected bool didOnce;

    protected void Start()
    {
        GetComponent<Renderer>().sharedMaterial.SetColor("_TopColor1", Color.black);
        GetComponent<Renderer>().sharedMaterial.SetColor("_MainColor1", Color.black);
        GetComponent<Renderer>().sharedMaterial.SetColor("_Emmision1", Color.black);
        Koreographer.Instance.RegisterForEvents(onHealBeat, OnHealBeat);
        Koreographer.Instance.RegisterForEvents(shootingBeat, OnShootingBeat);
    }
    
    // When the healing beat is active
    private void OnHealBeat(KoreographyEvent evt)
    {
        canHeal = true;
    }

    private void OnShootingBeat(KoreographyEvent evt)
    {
        if (isHealed)
        {
            StartCoroutine(ChangeCol());
        }
    }

    private IEnumerator ChangeCol()
    {
        GetComponent<Renderer>().material.DOColor(new Color(1, 1, 0), "_MainColor1", 1 * timing);
        yield return new WaitForSeconds(timing);
        GetComponent<Renderer>().material.DOColor(new Color(0.25f, 0.5f, 0.0f), "_MainColor1", 1 * timing);
    }

    void LateUpdate()
    {
        if (healer.inArea && canHeal && !isHealed) 
            Heal();
        else
            isHealing = false;
        
        canHeal = false;
        
        if (healAmt >= 72)
        {
            // We need this to not repeat since there are lasers that need to come out.
            if (!didOnce)
            {
                GetComponent<Renderer>().material.SetColor("_Emmision1", Color.white * 1.1f);
                isHealed = true;
                GameManager.Instance.UpdateGameState(GameState.Attack);
                didOnce = true;
                GetComponent<SphereCollider>().radius = 3.5f;
            }
            // send out laser to first heart
            sentOutLaser.gameObject.SetActive(true);
            if (_t > 1)
                return;
            
            sentOutLaser.MaxLength = Mathf.Lerp(0.0f, distanceToTravel, _t);
            _t += Time.deltaTime * speed;
        }
    }

    protected void Heal()
    {
        isHealing = true;
        
        healAmt += healRate * Time.deltaTime;

        Color topCol = Color.Lerp(Color.black, new Color(0.03f, 0.22f, 0.09f), healAmt / 72);
        Color mainCol = Color.Lerp(Color.black, new Color(0.25f, 0.5f, 0.0f), healAmt / 72);
        Color emission = Color.Lerp(Color.black, Color.white, healAmt / 72);
        GetComponent<Renderer>().material.SetColor("_TopColor1", topCol);
        GetComponent<Renderer>().material.SetColor("_MainColor1", mainCol);
        GetComponent<Renderer>().material.SetColor("_Emmision1", emission);
    }
}
