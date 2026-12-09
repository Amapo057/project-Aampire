using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] ghostPrefabs;
    [SerializeField] float spawnDistance = 4f;
    [SerializeField] private Transform targetPosition; 
    [SerializeField] private EnemyCount enemyCount;
    float spawnInterval = 5f;

    private float spawnTimer = 0f;
    // Update is called once per frame
    void Update()
    {
        spawnTimer += Time.deltaTime;
        if(spawnTimer >= spawnInterval)
        {
            int spawnNumber = UnityEngine.Random.Range(0, 3);
            Vector3 spawnPos = transform.TransformPoint(new Vector3(UnityEngine.Random.Range(-spawnDistance, spawnDistance), 0f, 0f));
            GameObject obj = Instantiate(ghostPrefabs[spawnNumber], spawnPos, transform.rotation);
            obj.GetComponent<MoveToDestination>().targetPosition = targetPosition;
            obj.GetComponent<Enemy>().enemyCount = enemyCount;
            spawnTimer = 0f;
            spawnInterval = UnityEngine.Random.Range(4f, 8f);
        }
        
    }
}
