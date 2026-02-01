using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System;
using SonicBloom.Koreo;
using UnityEngine;

public class HeartLaser : MonoBehaviour
{
    //[EventID] public string onBeatString;
    [SerializeField] private Heart focusedHeart;
    public bool canBeDrummed = true;
    public GameObject HitEffect;
    public GameObject HitEndEffect;
    public float HitOffset = 0;
    public bool useLaserRotation = false;

    public float MaxLength;

    private LineRenderer Laser;

    public float MainTextureLength = 1f;
    public float NoiseTextureLength = 1f;
    private Vector4 Length = new Vector4(1,1,1,1);
    
    //One activation per shoot
    private bool LaserSaver = false;
    private bool UpdateSaver = false;

    private bool healerDetected = false;
    //private bool heartHealed = false;

    private ParticleSystem[] Effects;
    private ParticleSystem[] Hit;
    
    // Get open/close beat events
    private BeatScript _beatScript;

    private bool doOnce;

    void Start ()
    {
        //Get LineRender and ParticleSystem components from current prefab;  
        Laser = GetComponent<LineRenderer>();
        Effects = GetComponentsInChildren<ParticleSystem>();
        Hit = HitEffect.GetComponentsInChildren<ParticleSystem>();
        
        // register to beat events
        //Koreographer.Instance.RegisterForEvents(onBeatString, OnBeatTrigger);
        _beatScript = GameObject.Find("KoreographerBeat").GetComponent<BeatScript>();
    }

    private void OnBeatTrigger(KoreographyEvent evt)
    {
        
    }

    void Update()
    {
        Laser.material.SetTextureScale("_MainTex", new Vector2(Length[0], Length[1]));                    
        Laser.material.SetTextureScale("_Noise", new Vector2(Length[2], Length[3]));
        //To set LineRender position
        if (Laser != null && UpdateSaver == false)
        {
            Laser.SetPosition(0, transform.position);
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, MaxLength))
            {
                // If detect hit with Healer
                if (hit.collider.gameObject.CompareTag("Healer"))
                {
                    if (!healerDetected)
                    {
                        hit.collider.gameObject.GetComponent<Healer>().LightVibrate();
                        // Hit event here
                        HitEffect.GetComponent<AudioSource>().Play();
                        
                        if (MaxLength <= 1.35f && canBeDrummed)
                        {
                            if (GameManager.Instance.ArenaNum == 1)
                            {
                                if (_beatScript.isTingOpen)
                                {
                                    MaxLength += 0.04f;
                                }
                            }
                            else
                            {
                                if (_beatScript.isStrumWindowOpen)
                                {
                                    MaxLength += 0.04f;
                                }
                            }
                        }
                        
                        healerDetected = true;
                    }
                    // Laser impact point moves with healer, 0.06 is to center on healer
                    HitEffect.SetActive(true);
                    HitEffect.transform.position = hit.point + hit.normal * -0.06f;
                    
                    if (useLaserRotation)
                        HitEffect.transform.rotation = transform.rotation;
                    else
                        HitEffect.transform.LookAt(hit.point + hit.normal);
                    
                    foreach (var AllPs in Effects)
                    {
                        if (!AllPs.isPlaying) AllPs.Play();
                    }
                    //Texture tiling
                    Length[0] = MainTextureLength * (Vector3.Distance(transform.position, hit.point));
                    Length[2] = NoiseTextureLength * (Vector3.Distance(transform.position, hit.point));
                }
                
                // If this hits another heart, begin healing that heart
                else if (hit.collider.gameObject.CompareTag("Heart"))
                {
                    if (!doOnce)
                    {
                        HitEffect.GetComponent<AudioSource>().Play();
                        doOnce = true;
                    }
                    
                    if (focusedHeart != null)
                    {
                        if (!focusedHeart.isHealed)
                            focusedHeart.canHeal = true;
                    }
                    
                    //End laser position if collides with object
                    Laser.SetPosition(1, hit.point);

                    HitEndEffect.transform.position = hit.point + hit.normal * HitOffset;
                    
                    foreach (var AllPs in Hit)
                    {
                        if (AllPs.isPlaying) AllPs.Stop();
                    }
                    
                    if (useLaserRotation)
                        HitEndEffect.transform.rotation = transform.rotation;
                    else
                        HitEndEffect.transform.LookAt(hit.point + hit.normal);
                    
                    healerDetected = false;
                }
                else
                {
                    healerDetected = false;
                    doOnce = false;
                    //Debug.Log("another object besides healer was detected");
                    
                    foreach (var AllPs in Hit)
                    {
                        if (AllPs.isPlaying) AllPs.Stop();
                    }
                }
            }
            else
            {
                //End laser position if doesn't collide with object
                var EndPos = transform.position + transform.forward * MaxLength;
                Laser.SetPosition(1, EndPos);
                HitEndEffect.transform.position = EndPos;
                foreach (var AllPs in Hit)
                {
                    if (AllPs.isPlaying) AllPs.Stop();
                }
                //Texture tiling
                Length[0] = MainTextureLength * (Vector3.Distance(transform.position, EndPos));
                Length[2] = NoiseTextureLength * (Vector3.Distance(transform.position, EndPos));

                healerDetected = false;
                doOnce = false;
                if (focusedHeart != null)
                    focusedHeart.canHeal = false;
            }
            //Insurance against the appearance of a laser in the center of coordinates!
            if (Laser.enabled == false && LaserSaver == false)
            {
                LaserSaver = true;
                Laser.enabled = true;
            }
        }

        // Slowly decrease maxlength over time
        if (MaxLength >= 0.8f && GameManager.Instance.ArenaNum == 2 && focusedHeart.isHealed == false)
            MaxLength -= Time.deltaTime * 0.02f;
    }

    // public void DisablePrepare()
    // {
    //     if (Laser != null)
    //     {
    //         Laser.enabled = false;
    //     }
    //     UpdateSaver = true;
    //     //Effects can = null in multiply shooting
    //     if (Effects != null)
    //     {
    //         foreach (var AllPs in Effects)
    //         {
    //             if (AllPs.isPlaying) AllPs.Stop();
    //         }
    //     }
    // }
}
