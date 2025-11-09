using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    public GameObject[] fruits;
    private float SpawnTimer = 2f;
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > SpawnTimer)
        {
            RandomSpawn();
            timer = 0;
        }
    }

    void RandomSpawn()
    {


        int RandomIndex = Random.Range(0, fruits.Length);
        Vector3 randomSpawnPosition = new Vector3(Random.Range(-17,-7),5, 23);

        Instantiate(fruits[RandomIndex], randomSpawnPosition, Quaternion.identity);
    }
}