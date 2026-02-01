using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SonicBloom.Koreo;
using UnityEngine;

public class MiniHeart : Heart
{
    private void Start()
    {
        Koreographer.Instance.RegisterForEvents(shootingBeat, OnShootingBeat);
    }
    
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
    
    private void LateUpdate()
    {
        if (canHeal && !isHealed)
        {
            Heal();
        }

        if (healAmt >= 72)
        {
            // We need this to not repeat since there are lasers that need to come out.
            if (!didOnce)
            {
                GetComponent<Renderer>().material.SetColor("_Emmision1", Color.white * 1.1f);
                isHealed = true;
                didOnce = true;
                if (GameManager.Instance.ArenaNum == 2)
                {
                    // This is for the first mini heart healing event. We need to increase it 
                    if (GameManager.Instance.AttackPhase == 1)
                    {
                        GameManager.Instance.AttackPhase++;
                        GameManager.Instance.UpdateGameState(GameState.Attack);
                    }
                }
            }

            // send out laser to first heart
            sentOutLaser.gameObject.SetActive(true);
            if (_t > 1)
                return;
            
            sentOutLaser.MaxLength = Mathf.Lerp(0.0f, distanceToTravel, _t);
            _t += Time.deltaTime * speed;
        }
    }
}
