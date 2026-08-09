using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor utility to create default prototype prefabs (Projectile/Enemy) so you don't have to create them manually.
/// Use AA -> Create Default Prefabs
/// </summary>
public class PrefabCreatorEditor
{
    [MenuItem("AA/Create Default Prefabs")]
    public static void CreateDefaultPrefabs()
    {
        string prefabDir = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(prefabDir)) AssetDatabase.CreateFolder("Assets", "Prefabs");

        // Projectile prefab
        GameObject proj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        proj.name = "AA_Projectile";
        var rb = proj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        proj.AddComponent<SphereCollider>();
        var projScript = proj.AddComponent<Projectile>();
        projScript.speed = 50f;
        string projPath = prefabDir + "/AA_Projectile.prefab";
        PrefabUtility.SaveAsPrefabAsset(proj, projPath);
        GameObject.DestroyImmediate(proj);

        // Enemy prefab
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "AA_Enemy";
        enemy.AddComponent<EnemyAI>();
        string enemyPath = prefabDir + "/AA_Enemy.prefab";
        PrefabUtility.SaveAsPrefabAsset(enemy, enemyPath);
        GameObject.DestroyImmediate(enemy);

        AssetDatabase.SaveAssets();
        Debug.Log("Created default prefabs in Assets/Prefabs: AA_Projectile, AA_Enemy");
    }
}
