using System;
using System.Collections;
using System.Collections.Generic;
using BNG;
using SonicBloom.Koreo;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnerManager : MonoBehaviour
{
    [SerializeField] private GameObject intObj;
    [SerializeField] [Range(0.0f, 2.0f)] private float xRange;
    [SerializeField] [Range(0.0f, 2.0f)] private float yRangeMin;
    [SerializeField] [Range(0.0f, 2.0f)] private float yRangeMax;
    [SerializeField] private GameObject[] seeds;
    [SerializeField] private MiniHeart trackedHeart;

    [EventID] public string onSpawnProjectile;
    public Transform target;
    private int spawnNum = 0;
    
    // Start is called before the first frame update
    // void Start()
    // {
    //     Koreographer.Instance.RegisterForEvents(onSpawnProjectile, SpawnObj);
    // }

    private void OnEnable()
    {
        Koreographer.Instance.RegisterForEvents(onSpawnProjectile, SpawnObj);
    }

    private void OnDisable()
    {
        Koreographer.Instance.UnregisterForEvents(onSpawnProjectile, SpawnObj);
    }
    
    void SpawnObj(KoreographyEvent evt)
    {
        // Signals the end of the enemy wave
        if (evt.HasTextPayload())
        {
            if (GameManager.Instance.AttackPhase == 1 || GameManager.Instance.AttackPhase == 3)
            {
                GameManager.Instance.UpdateGameState(GameState.Victory);
            }
            else
            {
                // Move on to the next attack phase/healing event
                if (trackedHeart.isHealed)
                {
                    Debug.Log("Tracked Heart name:" + trackedHeart.name);
                    Debug.Log("Is tracked heart healed? " + trackedHeart.isHealed);
                    GameManager.Instance.AttackPhase++;
                    GameManager.Instance.UpdateGameState(GameState.Attack);
                }
                // Repeat the attack phase if the user fails
                else
                {
                    Debug.Log("Failed to heal beat heart, redoing combat section!");
                    Debug.Log("Tracked Heart name: " + trackedHeart.name);
                    foreach (GameObject seed in seeds)
                    {
                        if (!seed.activeSelf)
                        {
                            seed.SetActive(true);
                        }
                    }

                    spawnNum = 0;
                    GameManager.Instance.UpdateGameState(GameState.Attack);
                }
            }
        }
        else
        {
            GameObject x = Instantiate(intObj, new Vector3(transform.position.x - Random.Range(-xRange, xRange), 
                transform.position.y - Random.Range(-yRangeMin, yRangeMax), transform.position.z), transform.rotation);
            x.GetComponent<ShootablePlant>().spawnManager = GetComponent<SpawnerManager>();
        
            seeds[spawnNum].SetActive(false);
            spawnNum++;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.5f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, 
            new Vector3(xRange, Mathf.Abs(yRangeMin) + yRangeMax, 0.1f));
    }
}
