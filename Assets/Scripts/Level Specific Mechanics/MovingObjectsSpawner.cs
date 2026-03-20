using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObjectsSpawner : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    [SerializeField] private float minSpawnRate = 1f;
    [SerializeField] private float maxSpawnRate = 2.5f;
    [SerializeField] private float minObjectSpeed = 2f;
    [SerializeField] private float maxObjectSpeed = 4f;

    private int lastSpawnPointUsed = -1;
    private ObjectPool pool;

    private void Start()
    {
        pool = GetComponent<ObjectPool>();
        StartCoroutine(SpawnObject());
    }

    private IEnumerator SpawnObject()
    {
        int randomSpawnIndex = Random.Range(0, spawnPoints.Count);
        if (randomSpawnIndex == lastSpawnPointUsed)
        {
            if (randomSpawnIndex < spawnPoints.Count - 1)
            {
                randomSpawnIndex++;
            }
            else
            {
                randomSpawnIndex--;
            }
        }
        lastSpawnPointUsed = randomSpawnIndex;

        GameObject newMovingObject = pool.GetObject();
        newMovingObject.transform.position = spawnPoints[randomSpawnIndex].position;
        newMovingObject.transform.rotation = Quaternion.identity;
        MovingObject movingObject = newMovingObject.GetComponent<MovingObject>();
        float moveSpeed = Random.Range(minObjectSpeed, maxObjectSpeed);
        movingObject.SetMoveSpeed(moveSpeed);

        float nextSpawnRate = Random.Range(minSpawnRate, maxSpawnRate);
        yield return new WaitForSeconds(nextSpawnRate);

        StartCoroutine(SpawnObject());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        MovingObject movingObject = collision.GetComponent<MovingObject>();
        if (movingObject != null)
        {
            movingObject.Disable();
        }
    }
}
