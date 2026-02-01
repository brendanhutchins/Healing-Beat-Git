using System;
using System.Collections;
using System.Collections.Generic;
using BNG;
using DG.Tweening;
using SonicBloom.Koreo;
using UnityEngine;
using SonicBloom.Koreo.Players;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    [SerializeField] private ScreenFader _screenFader;
    [SerializeField] private EnemyManager _enemyManager;
    [SerializeField] private GameObject _cellVines;
    //[SerializeField] private GameObject _bgVines;
    [SerializeField] private HeartLaser _firstHeartLaser;
    [Header("Victory Sounds")]
    [SerializeField] private AudioSource _happyShine;
    [SerializeField] private AudioSource victoryMusic;
    
    [Header("Allen Narration")]
    [SerializeField] private AudioClip introNar;
    [SerializeField] private AudioClip jumpPrep;
    [SerializeField] private AudioClip testReminder;
    //[SerializeField] private AudioClip combatNar;
    [SerializeField] private AudioClip heartString;
    [SerializeField] private AudioClip headsUp;
    [SerializeField] private AudioClip victoryOne;

    [Header("For Arena 2")] 
    [SerializeField] private AudioClip combat2;
    [SerializeField] private AudioClip combat2Fail;
    [SerializeField] private AudioClip combat3;
    [SerializeField] private AudioSource drumBeatSource;
    [SerializeField] private AudioSource shootingSource;

    [Header("Arena 2 Combat Loops")]
    [SerializeField] private AudioSource combatL1;
    [SerializeField] private AudioSource combatL2;
    [SerializeField] private AudioSource combatL3;
    //[SerializeField] private AudioClip combat4;

    [Header("Koreographers")]
    [SerializeField] private SimpleMusicPlayer firstHealPhase;
    [SerializeField] private SimpleMusicPlayer enemySpawnKoreo;
    [SerializeField] private AudioSource enemySpawnAudioSource;
    [SerializeField] private MultiMusicPlayer attackPhaseOne;
    [SerializeField] private MultiMusicPlayer attackLoops;

    [SerializeField] private Healer _healer;
    private bool _didOnce;
    private bool _attackPhaseTwoPlayed;

    // For timer for reminder
    private float startTime;
    private bool keepTiming;
    private float timer;

    void Awake()
    {
        GameManager.OnGameStateChanged += GameManagerOnGameStateChanged;
    }

    // Unsubscribe from those events to avoid memory leaks
    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnGameStateChanged;
    }

    private void GameManagerOnGameStateChanged(GameState state)
    {
        Debug.Log("Event received! State is: " + state);
        switch (state)
        {
            case GameState.Intro:
                PlayIntro();
                break;
            case GameState.Heal:
                audioSource.Stop();
                StopTimer();
                if (GameManager.Instance.ArenaNum == 1)
                {
                    StartCoroutine(Arena1Heal());
                }
                else
                {
                    firstHealPhase.Play();
                }
                break;
            case GameState.Attack:
                StopTimer();
                StartCombat();
                break;
            case GameState.Victory:
                StartVictory();
                break;
            case GameState.Void:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, null);
        }
    }

    // Timer stuff for reminder to play again
    void Update()
    {
        if (keepTiming)
        {
            UpdateTime();
            if (timer >= 15.0f && !_didOnce)
            {
                audioSource.clip = testReminder;
                audioSource.Play();
                _didOnce = true;
            }
        }
    }
    void UpdateTime()
    {
        timer = Time.time - startTime;
        //Debug.Log(timer.ToString());
    }
    void StartTimer()
    {
        keepTiming = true;
        startTime = Time.time;
    }
    void StopTimer()
    {
        keepTiming = false;
    }
    
    private void PlayIntro()
    {
        StartCoroutine(PlantIntro(introNar));
    }

    IEnumerator PlantIntro(AudioClip introNarration = null)
    {
        yield return new WaitForSeconds(2.0f);
        if (introNar != null)
        {
            audioSource.clip = introNar;
            audioSource.Play();
            yield return new WaitForSeconds(introNar.length);
            _healer.introDone = true;
            StartTimer();
        }
        else
        {
            GameManager.Instance.UpdateGameState(GameState.Heal);
        }
    }

    IEnumerator Arena1Heal()
    {
        // Play jump prep audio
        audioSource.clip = jumpPrep;
        audioSource.Play();
        
        yield return new WaitForSeconds(jumpPrep.length + 1.0f);
        firstHealPhase.Play();
    }
    
    public void StartCombat()
    {
        int attackPhase = GameManager.Instance.AttackPhase;
        Debug.Log("Current attack phase is: " + attackPhase);
        switch (attackPhase)
        {
            case 0:
                break;
            case 1:
                StartCoroutine(CombatOne());
                break;
            case 2:
                StartCoroutine(CombatTwo());
                break;
            case 3:
                StartCoroutine(CombatThree());
                break;
            // case 4:
            //     StartCoroutine(CombatFour());
            //     break;
            default:
                throw new ArgumentOutOfRangeException(nameof(attackPhase), attackPhase, null);
        }

    }
    IEnumerator CombatOne()
    {
        // Stop healing phase koreographer
        firstHealPhase.Stop();
        
        // Play the heart string intro at the beginning of arena 1
        if (GameManager.Instance.ArenaNum == 1)
        {
            // Play heart string introduction
            audioSource.clip = heartString;
            audioSource.Play();
        
            // Set volume of backing track lower for narration to be clearer
            attackPhaseOne.Volume = 0.2f;
            attackPhaseOne.Play();
        
            yield return new WaitForSeconds(audioSource.clip.length + 1.0f);
        }
        else
        {
            // Set volume of backing track lower for narration to be clearer
            attackPhaseOne.Volume = 0.2f;
            attackPhaseOne.Play();
            combatL1.volume = 0.2f;
            attackLoops.Play();
        }
        
        // Play audio alerting the enemy is here
        audioSource.clip = headsUp;
        audioSource.Play();
        
        // Move enemy plant into place
        _enemyManager.MoveEnemy();
        if (GameManager.Instance.ArenaNum == 1)
        {
            attackPhaseOne.Volume = 0.8f;
        }
        else
        {
            yield return new WaitForSeconds(audioSource.clip.length);
            shootingSource.volume = 0.8f;
            combatL1.volume = 0.8f;
        }

        enemySpawnKoreo.Play();
        enemySpawnAudioSource.volume = 0.0f;
    }

    IEnumerator CombatTwo()
    {
        enemySpawnKoreo.Stop();
        attackPhaseOne.Volume = 0.2f;
        
        // Play combat loop 2
        combatL1.volume = 0.0f;
        combatL2.volume = 0.2f;

        // Allen narration
        if (!_attackPhaseTwoPlayed)
        {
            audioSource.clip = combat2;
            _attackPhaseTwoPlayed = true;
        }
        else
        {
            audioSource.clip = combat2Fail;
        }
        
        audioSource.Play();
        
        _enemyManager.MoveEnemy(1);
        yield return new WaitForSeconds(audioSource.clip.length);
        attackPhaseOne.Volume = 0.8f;
        combatL2.volume = 0.8f;
        enemySpawnKoreo.Play();
        enemySpawnAudioSource.volume = 0.0f;
    }

    IEnumerator CombatThree()
    {
        _enemyManager.DefeatEnemy(1);
        enemySpawnKoreo.Stop();
        attackPhaseOne.Volume = 0.2f;
        
        // Play combat loop 3
        combatL2.volume = 0.0f;
        combatL3.volume = 0.2f;

        audioSource.clip = combat3;
        audioSource.Play();
        
        _enemyManager.MoveEnemy(2);
        yield return new WaitForSeconds(audioSource.clip.length);
        
        attackPhaseOne.Volume = 0.8f;
        combatL3.volume = 0.8f;
        
        enemySpawnKoreo.Play();
        enemySpawnAudioSource.volume = 0.0f;
    }

    // IEnumerator CombatFour()
    // {
    //     _enemyManager.DefeatEnemy(2);
    //     enemySpawnKoreo.Stop();
    //     attackPhaseOne.Volume = 0.2f;
    //
    //     audioSource.clip = combat4;
    //     audioSource.Play();
    //     
    //     _enemyManager.MoveEnemy();
    //     yield return new WaitForSeconds(audioSource.clip.length);
    //     attackPhaseOne.Volume = 0.8f;
    //     enemySpawnKoreo.Play();
    //     enemySpawnAudioSource.volume = 0.0f;
    // }

    // Play victory speech after successful enemy wave
    public void StartVictory()
    {
        int attackPhase = GameManager.Instance.AttackPhase;
        switch (attackPhase)
        {
            case 0:
                break;
            case 1:
                if (GameManager.Instance.ArenaNum == 1)
                    StartCoroutine(A1Victory(attackPhaseOne, victoryOne));
                else
                {
                    StartCoroutine(nameof(HeartStringIntro));
                }
                break;
            case 3:
                StartCoroutine(A1Victory(attackPhaseOne, victoryOne));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(attackPhase), attackPhase, null);
        }
    }
    
    // Arena One Final victory
    IEnumerator A1Victory(MultiMusicPlayer multiMusicPlayer, AudioClip victory)
    {
        audioSource.clip = victory;
        audioSource.Play();
        multiMusicPlayer.Volume = 0.0f;

        if (GameManager.Instance.ArenaNum == 1)
            _enemyManager.DefeatEnemy();
        else
        {
            combatL3.volume = 0.0f;
            _enemyManager.DefeatEnemy(2);
        }
        
        _happyShine.Play();
        victoryMusic.Play();
        _cellVines.transform.DOMove(new Vector3(_cellVines.transform.position.x, -2, _cellVines.transform.position.z), 3.0f);
        yield return new WaitForSeconds(3.0f);
        yield return new WaitForSeconds(audioSource.clip.length);
        //multiMusicPlayer.Volume = 0.8f;
        GameManager.Instance.GetComponent<SceneLoader>().LoadScene("Void");
    }

    // Heart String intro
    IEnumerator HeartStringIntro()
    {
        _enemyManager.DefeatEnemy();
        enemySpawnKoreo.Stop();

        audioSource.clip = heartString;
        audioSource.Play();
        attackPhaseOne.Volume = 0.2f;
        yield return new WaitForSeconds(audioSource.clip.length);
        _firstHeartLaser.canBeDrummed = true;
        //attackPhaseOne.Volume = 0.8f;
        drumBeatSource.volume = 0.8f;
        
        StartTimer();
    }
}
