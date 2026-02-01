using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartEndManager : MonoBehaviour
{
    [SerializeField] GameObject menus;
    [SerializeField] private GameObject finalNote;
    [SerializeField] GameObject credits;
    [SerializeField] Material healedSkybox;
    
    // Start is called before the first frame update
    void Start()
    {
        menus.SetActive(true);
        credits.SetActive(false);
        finalNote.SetActive(false);
        
        if (GameManager.Instance.ArenaNum == 2)
        {
            menus.SetActive(false);
            credits.SetActive(false);
            finalNote.SetActive(true);
            RenderSettings.skybox = healedSkybox;
        }
    }
}
