using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnDelay = 1.5f;
    public float minY = -1f;
    public float maxY = 1f;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnPipe", 0f, spawnDelay);
    }

    void SpawnPipe()
    {
        float randomY = Random.Range(minY, maxY);
        Instantiate(pipePrefab, new Vector3(transform.position.x, randomY, 0), Quaternion.identity);
    }
}
