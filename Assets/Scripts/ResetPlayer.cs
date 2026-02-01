using System;
using System.Collections;
using System.Collections.Generic;
using BNG;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResetPlayer : MonoBehaviour
{
    [Tooltip("Input Action used to initiate slow time")]
    public InputActionReference ResetAction;

    // private void Update()
    // {
    //     if (ResetInputDown)
    //     {
    //         
    //     }
    // }

    public void ResetInputDown()
    {
        if (InputBridge.Instance.YButton)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // public void OnReset(InputValue value)
    // {
    //     SceneManager.LoadScene(0);
    // }
}
