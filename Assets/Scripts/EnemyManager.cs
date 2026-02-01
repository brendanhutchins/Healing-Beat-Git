using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemies")] 
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] enemyPlaces;


    public void MoveEnemy(int i = 0)
    {
        enemies[i].SetActive(true);
        enemies[i].GetComponentInChildren<SpawnerManager>().enabled = true;
        if (enemies[i].transform.position != enemyPlaces[i].position)
            enemies[i].transform.DOMove(enemyPlaces[i].position, 5.0f);
    }

    public void DefeatEnemy(int i = 0)
    {
        enemies[i].transform.DOMove(new Vector3(enemyPlaces[i].position.x, -2, enemyPlaces[i].position.z), 5.0f);
        StartCoroutine(DeactivateEnemy(i));
    }

    IEnumerator DeactivateEnemy(int i)
    {
        // Only execute if the enemy is already not active
        if (enemies[i].activeSelf)
        {
            yield return new WaitForSeconds(5.0f);
            enemies[i].GetComponentInChildren<SpawnerManager>().enabled = false;
        }
    }
}
