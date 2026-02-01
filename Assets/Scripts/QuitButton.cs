using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    private GameManager _gameManager;
    private void Start()
    {
        _gameManager = GameManager.Instance;
    }

    public void Quit()
    {
        _gameManager.Quit();
    }
}
