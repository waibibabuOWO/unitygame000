using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMange : MonoBehaviour
{
    private GameObject[] enemys;
    void Start()
    {
        enemys = Resources.LoadAll<GameObject>("Enemys");
        InvokeRepeating("CreateEnemy", 0, 1.5f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            CreateEnemy();
        }
    }
    private void CreateEnemy()
    {
        GameObject enemy = Instantiate(enemys[Random.Range(0, enemys.Length)]);
        enemy.transform.position = new Vector3(Random.Range(-10f, 10f), 18, -1);
        enemy.AddComponent<EnemyAI>();
        enemy.GetComponent<EnemyAI>().speed = Random.Range(2, 6);
    }
}
