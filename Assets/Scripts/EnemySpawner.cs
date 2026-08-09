using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple spawner that keeps up to `maxEnemies` alive and respawns at intervals.
/// Place spawn points as child objects or assign transforms in the inspector.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int maxEnemies = 6;
    public float spawnInterval = 4f;

    private List<GameObject> alive = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // cleanup dead
            alive.RemoveAll(x => x == null);

            if (alive.Count < maxEnemies && enemyPrefab != null && spawnPoints != null && spawnPoints.Length > 0)
            {
                Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                var go = Instantiate(enemyPrefab, sp.position, sp.rotation);
                alive.Add(go);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void OnDrawGizmos()
    {
        if (spawnPoints == null) return;
        Gizmos.color = Color.red;
        foreach (var sp in spawnPoints)
        {
            if (sp == null) continue;
            Gizmos.DrawWireSphere(sp.position, 0.5f);
        }
    }
}
