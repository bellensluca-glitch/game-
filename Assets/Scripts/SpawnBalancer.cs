using UnityEngine;

/// <summary>
/// SpawnBalancer tweaks spawning rates based on average alive count and difficulty multiplier.
/// Attach to the EnemySpawner GameObject and call Evaluate() periodically.
/// </summary>
public class SpawnBalancer : MonoBehaviour
{
    public EnemySpawner spawner;
    public float difficultyMultiplier = 1f; // >1 harder, <1 easier

    public int minEnemies = 2;
    public int maxEnemiesCap = 20;

    public void Evaluate()
    {
        if (spawner == null) return;
        int current = spawner.transform.childCount; // quick heuristic
        // set target max based on difficulty
        int targetMax = Mathf.Clamp(Mathf.RoundToInt(6 * difficultyMultiplier), minEnemies, maxEnemiesCap);
        spawner.maxEnemies = targetMax;
        // decrease interval slightly when fewer enemies
        spawner.spawnInterval = Mathf.Clamp(4f / difficultyMultiplier, 1f, 6f);
    }
}
