using UnityEngine;
using System.Collections.Generic;

public class LowPolySpawner : MonoBehaviour
{
    public List<GameObject> prefabs;
    public int spawnCount = 100;
    public float radius = 50f;
    public LayerMask groundMask;

    void Start()
    {
        if (prefabs == null || prefabs.Count == 0) return;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 pos = RandomPointOnTerrain();
            GameObject p = Instantiate(prefabs[Random.Range(0, prefabs.Count)], pos, Quaternion.Euler(0, Random.Range(0, 360), 0), transform);
            float s = Random.Range(0.6f, 1.6f);
            p.transform.localScale = Vector3.one * s;
        }
    }

    Vector3 RandomPointOnTerrain()
    {
        Vector2 r = Random.insideUnitCircle * radius;
        Vector3 p = new Vector3(r.x, 100f, r.y) + transform.position;
        RaycastHit hit;
        if (Physics.Raycast(p, Vector3.down, out hit, 200f, groundMask))
        {
            return hit.point;
        }
        return new Vector3(r.x, 0, r.y) + transform.position;
    }
}
