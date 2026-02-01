using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State;
    private int _arenaNum;
    private int _attackPhase;
    private int _voidNum = -1;

    private int _tempScore;
    private int _timeScore; // This comes into play in Arena 2 primarily, but we can have one in arena one for healing part

    private int _missed;

    public int BadShots { get; private set; }
    public int OkShots { get; private set; }
    public int GoodShots { get; private set; }
    public int GreatShots { get; private set; }
    public int PerfectShots { get; private set; }
    
    public static event Action<GameState> OnGameStateChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // always start with intro dialog
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AttackPhase = 1;

        switch (SceneManager.GetActiveScene().name)
        {
            case "Void":
                VoidNum++;
                UpdateGameState(GameState.Void);
                break;
            case "Plant1":
                ArenaNum = 1;
                Debug.Log("Arena Num is: " + ArenaNum);
                UpdateGameState(GameState.Intro);
                break;
            case "Plant2":
                ArenaNum = 2;
                Debug.Log("Arena Num is: " + ArenaNum);
                UpdateGameState(GameState.Intro);
                break;
        }
    }

    public void UpdateGameState(GameState newState)
    {
        State = newState;

        switch (newState)
        {
            case GameState.Intro:
                break;
            case GameState.Heal:
                break;
            case GameState.Attack:
                break;
            case GameState.Victory:
                //Debug.Log("Final Score is: " + ArenaOneScore);
                break;
            case GameState.Void:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }

        OnGameStateChanged?.Invoke(newState);
    }

    // Which arena we are in (1,2,3)
    public int ArenaNum
    {
        get => _arenaNum;
        set => _arenaNum = value;
    }

    public int VoidNum
    {
        get => _voidNum;
        set => _voidNum = value;
    }

    // What phase of attack are we, typically gotten from how many healers we've healed
    public int AttackPhase
    {
        get => _attackPhase;
        set => _attackPhase = value;
    }

    // Each projectile's individual score
    public int TempScore
    {
        //get => tempScore;
        set => _tempScore = value;
    }

    public int ArenaOneScore { get; private set; }
    
    public int ArenaTwoScore { get; private set; }

    public int NumShots { get; set; }
    
    // Arena one total score
    public int ChangeScore(int timesHit)
    {
        int scoreOfSeed = _tempScore / timesHit;
        
        if (_arenaNum == 1)
        {
            ArenaOneScore += scoreOfSeed;
        }
        else
        {
            ArenaTwoScore += scoreOfSeed;
        }

        // Add to whatever seed amount is listed below
        switch (scoreOfSeed)
        {
            case < 75:
                BadShots++;
                break;
            case >= 75 and < 125:
                OkShots++;
                break;
            case >= 125 and < 150:
                GoodShots++;
                break;
            case >= 150 and < 200:
                GreatShots++;
                break;
            case 200:
                PerfectShots++;
                break;
        }

        return scoreOfSeed;
    }

    public void Quit()
    {
        Application.Quit();
    }
}

public enum GameState
{
    Intro,
    Heal,
    Attack,
    Victory,
    Void
}
