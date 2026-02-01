using System;
using System.Collections;
using System.Collections.Generic;
using BNG;
using TMPro;
using UnityEngine;

public class VOIDMANAGER : MonoBehaviour
{
    //[SerializeField] private GameObject[] menus;
    [SerializeField] private GameObject voidOneMenus;
    [SerializeField] private GameObject voidTwoMenus;
    [SerializeField] private GameObject voidTwoStartAudio;
    [SerializeField] private GameObject note;
    [SerializeField] private GameObject scoreBoard;
    [SerializeField] private GameObject circleIndicator;

    [Header("Changeable numbers")] 
    [SerializeField] private TextMeshProUGUI shotStats;
    //[SerializeField] private TextMeshProUGUI accuracyStats;
    [SerializeField] private TextMeshProUGUI scoreStats;

    public List<int> shots;
    private int[] startingArray = new int[5]; // 5 values to keep track of

    private float _accuracy;
    private int _arenaOneScore;
    private int _arenaTwoScore;

    private void Start()
    {
        GameManager gameManager = GameManager.Instance;

        Invoke(nameof(TurnMenusInvisible), 1.0f);
        
        scoreBoard.SetActive(false);

        // Wait for the note object to come up to activate the circle indicator
        if (gameManager.VoidNum == 0)
        {
            Invoke("ActivateCircleIndicator", 4.0f);
        }
        
        // If we are not in the introductory void level
        else
        {
            note.SetActive(false);
            scoreBoard.SetActive(true);
            InitializeMenu();
            shotStats.text = "" + gameManager.PerfectShots;
            // shotStats.text = "" + gameManager.PerfectShots + " " + gameManager.GreatShots + " "
            //                          + gameManager.GoodShots + " " + gameManager.OkShots + " " + gameManager.BadShots;
            float numShots = (float) gameManager.NumShots;
            
            switch (gameManager.VoidNum)
            {
                // After plant 1
                case 1:
                    // Number of seeds in arena 1
                    _accuracy = 25.0f / numShots * 100.0f;

                    _arenaOneScore = gameManager.ArenaOneScore;
                    scoreStats.text = _arenaOneScore.ToString();
                    break;
                // After plant 2
                case 2:
                    // Number of seeds in arena 2
                    _accuracy = 25.0f / numShots * 100.0f;

                    _arenaTwoScore = gameManager.ArenaTwoScore;
                    scoreStats.text = _arenaTwoScore.ToString();
                    break;
            }
            // Display accuracy
            //accuracyStats.text = _accuracy.ToString("0.0") + "%";
        }
    }

    void InitializeMenu()
    {
        shots = new List<int>(startingArray);
    }

    public void SendResults()
    {
        GameManager gameManager = GameManager.Instance;
        
        shots[0] = gameManager.PerfectShots;
        shots[1] = gameManager.GreatShots;
        shots[2] = gameManager.GoodShots;
        shots[3] = gameManager.OkShots;
        shots[4] = gameManager.BadShots;

        for (int i = 0; i < shots.Count; i++)
        {
            Debug.Log(shots[i]);
        }

        scoreBoard.SetActive(false);

        switch (gameManager.VoidNum)
        {
            // After plant 1
            case 1:
                gameManager.GetComponent<DataCollection>().SaveResults(1, shots, _accuracy, _arenaOneScore);
                // Play void 2 audio source (and instructions)
                voidTwoStartAudio.SetActive(true);
                break;
            case 2:
                gameManager.GetComponent<DataCollection>().SaveResults(2, shots, _accuracy, _arenaTwoScore);
                gameManager.GetComponent<SceneLoader>().LoadScene("Start_Screen");
                break;
        }
    }

    void ActivateCircleIndicator()
    {
        circleIndicator.SetActive(true);
    }
    
    // we need this otherwise the menu things are jacked up
    void TurnMenusInvisible()
    {
        // foreach (GameObject menu in menus)
        // {
        //     menu.SetActive(false);
        // }
        voidOneMenus.SetActive(false);
        voidTwoMenus.SetActive(false);
    }
}
