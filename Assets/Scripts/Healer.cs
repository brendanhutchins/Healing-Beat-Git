using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Authentication;
using UnityEngine;
using BNG;
using SonicBloom.Koreo;
using DistantLands;

public class Healer : GrabbableEvents
{
    public bool inArea;
    public GameObject wandParticles;
    public GameObject sphereIndicator;
    
    public Heart focusedHeart;
    public bool introDone;
    private bool _activateParticles;
    private bool _hapticsCoroutineStarted;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Heart1")
        {
            if (GameManager.Instance.ArenaNum == 1 && GameManager.Instance.State == GameState.Intro && introDone)
            {
                Debug.Log("Triggering message!");
                GameManager.Instance.UpdateGameState(GameState.Heal);
            }
            // Vibrate controller
            LightVibrate();
            inArea = true;
            sphereIndicator.GetComponent<Renderer>().material.color = Color.cyan;
            Heal();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Heart1")
        {
            inArea = false;
            sphereIndicator.GetComponent<Renderer>().material.color = Color.white;
        }
    }

    private void LateUpdate()
    {
        if (inArea) 
        {
            Heal();
        }
        else
        {
            wandParticles.SetActive(false);
            _activateParticles = false;
        }
        
        if (Input.GetKeyDown("b"))
        {
            focusedHeart.healAmt = 72;
            HealHeartFully();
        }
    }

    private void Heal()
    {
        if (focusedHeart.healAmt <= 72)
        {
            // If the focused heart is being healed correctly
            if (focusedHeart.isHealing)
            {
                if (!_hapticsCoroutineStarted)
                {
                    _hapticsCoroutineStarted = true;
                    StartCoroutine(HealingHaptics());
                }
                // If the particles are not active, deactivate particles
                if (!_activateParticles)
                {
                    wandParticles.SetActive(true);
                    _activateParticles = true;
                }
            }
            else
            {
                wandParticles.SetActive(false);
                _activateParticles = false;
            }
        }
        if (focusedHeart.isHealed)
        {
            HealHeartFully();
        }
    }

    private void HealHeartFully()
    {
        wandParticles.SetActive(false);
        _activateParticles = false;
    }

    private IEnumerator HealingHaptics()
    {
        if (inArea)
        {
            if (focusedHeart.canHeal)
            {
                input.VibrateController(0.1f, 0.5f, 0.1f, thisGrabber.HandSide);
            }
        }
        else
        {
            _hapticsCoroutineStarted = false;
            yield break;
        }

        yield return new WaitForSeconds(0.1f);
        StartCoroutine(HealingHaptics());
    }

    public void LightVibrate()
    {
        input.VibrateController(0.1f, 0.2f, 0.1f, thisGrabber.HandSide);
    }
}
