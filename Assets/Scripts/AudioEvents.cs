using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AudioEvents : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private bool startOnAwake;
    [SerializeField] private float startDelay = 1.0f;
    
    [Header("Unity Events")]
    [SerializeField] UnityEvent atEndOfAudioClip;
    

    void Awake()
    {
        if (audioSource == null)
        {
            try
            {
                audioSource = GetComponent<AudioSource>();
            }
            catch
            {
                Debug.LogError("No provided AudioSource!");
            }
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        if (startOnAwake)
        {
            if (audioSource.clip != null)
            {
                StartCoroutine("EndOfClip");
            }
        }
    }

    public void DoAudioEvents()
    {
        StartCoroutine("EndOfClip");
    }

    IEnumerator EndOfClip()
    {
        yield return new WaitForSeconds(audioSource.clip.length + startDelay);
        atEndOfAudioClip.Invoke();
    }
}
