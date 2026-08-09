using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor utility: creates prototype prefabs, a Weapon asset and a ready-to-play test scene.
/// Menu: AA -> Setup Project and Scene
/// Run this in the Unity Editor (2022.3.x). It is safe to run multiple times — it overwrites/updates assets.
/// </summary>
public class AASetupEditor
{
    [MenuItem("AA/Setup Project and Scene")]
    public static void SetupProjectAndScene()
    {
        // create folders
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Audio");

        // create projectile prefab
        string projPath = "Assets/Prefabs/AA_Projectile.prefab";
        GameObject proj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        proj.name = "AA_Projectile";
        var rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        if (proj.GetComponent<SphereCollider>() == null) proj.AddComponent<SphereCollider>();
        if (proj.GetComponent<Projectile>() == null) proj.AddComponent<Projectile>();
        PrefabUtility.SaveAsPrefabAsset(proj, projPath);
        GameObject.DestroyImmediate(proj);

        // create enemy prefab
        string enemyPath = "Assets/Prefabs/AA_Enemy.prefab";
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "AA_Enemy";
        if (enemy.GetComponent<EnemyAI>() == null) enemy.AddComponent<EnemyAI>();
        PrefabUtility.SaveAsPrefabAsset(enemy, enemyPath);
        GameObject.DestroyImmediate(enemy);

        // create Weapon ScriptableObject asset
        string weaponPath = "Assets/Weapons/DefaultWeapon.asset";
        EnsureFolder("Assets/Weapons");
        Weapon w = ScriptableObject.CreateInstance<Weapon>();
        w.weaponName = "Starter Pistol";
        w.damage = 25f;
        w.fireRate = 3f;
        w.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(projPath);
        w.projectileSpeed = 60f;
        AssetDatabase.CreateAsset(w, weaponPath);

        // create HUD prefab (Canvas)
        string hudPath = "Assets/Prefabs/AA_HUD.prefab";
        GameObject canvasGO = new GameObject("AA_HUD");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // health text
        GameObject healthGO = new GameObject("HealthText");
        healthGO.transform.SetParent(canvasGO.transform);
        var healthText = healthGO.AddComponent<Text>();
        healthText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        healthText.fontSize = 18;
        healthText.alignment = TextAnchor.UpperLeft;
        healthText.rectTransform.anchoredPosition = new Vector2(12, -12);
        healthText.rectTransform.anchorMin = new Vector2(0, 1);
        healthText.rectTransform.anchorMax = new Vector2(0, 1);

        // mission text
        GameObject missionGO = new GameObject("MissionText");
        missionGO.transform.SetParent(canvasGO.transform);
        var missionText = missionGO.AddComponent<Text>();
        missionText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        missionText.fontSize = 16;
        missionText.alignment = TextAnchor.UpperCenter;
        missionText.rectTransform.anchoredPosition = new Vector2(0, -12);
        missionText.rectTransform.anchorMin = new Vector2(0.5f, 1);
        missionText.rectTransform.anchorMax = new Vector2(0.5f, 1);

        // crosshair
        GameObject crossGO = new GameObject("Crosshair");
        crossGO.transform.SetParent(canvasGO.transform);
        var img = crossGO.AddComponent<Image>();
        img.color = Color.white;
        img.rectTransform.sizeDelta = new Vector2(6, 6);
        img.rectTransform.anchoredPosition = Vector2.zero;
        img.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        img.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

        // attach HUDManager
        var hudManager = canvasGO.AddComponent<HUDManager>();
        hudManager.healthText = healthText;
        hudManager.missionTitleText = missionText;
        hudManager.crosshair = img;

        PrefabUtility.SaveAsPrefabAsset(canvasGO, hudPath);
        GameObject.DestroyImmediate(canvasGO);

        // create Player prefab
        string playerPath = "Assets/Prefabs/AA_Player.prefab";
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "AA_Player";
        // remove collider that Capsule primitive added and use CharacterController
        var oldCol = player.GetComponent<Collider>();
        if (oldCol != null) GameObject.DestroyImmediate(oldCol);
        var cc = player.AddComponent<CharacterController>();
        var pc = player.AddComponent<PlayerController>();
        var pw = player.AddComponent<PlayerWeapon>();
        var recoil = player.AddComponent<WeaponRecoil>();
        var hit = player.AddComponent<HitFeedback>();
        // create a child muzzle
        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(player.transform);
        muzzle.transform.localPosition = new Vector3(0, 1.2f, 0.6f);
        pw.muzzleTransform = muzzle.transform;
        // assign default weapon asset
        var weaponAsset = AssetDatabase.LoadAssetAtPath<Weapon>(weaponPath);
        pw.defaultWeapon = weaponAsset;

        PrefabUtility.SaveAsPrefabAsset(player, playerPath);
        GameObject.DestroyImmediate(player);

        // create AudioManager prefab
        string audioPath = "Assets/Prefabs/AA_AudioManager.prefab";
        GameObject audioGO = new GameObject("AA_AudioManager");
        var audioManager = audioGO.AddComponent<AudioManager>();
        var musicSource = audioGO.AddComponent<AudioSource>();
        var sfxSource = audioGO.AddComponent<AudioSource>();
        musicSource.loop = true;
        audioManager.musicSource = musicSource;
        audioManager.sfxSource = sfxSource;
        PrefabUtility.SaveAsPrefabAsset(audioGO, audioPath);
        GameObject.DestroyImmediate(audioGO);

        // create a new scene and populate
        Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        // instantiate prefabs into scene
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerPath);
        var spawnedPlayer = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        spawnedPlayer.transform.position = new Vector3(0, 1, -6);

        var audioPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(audioPath);
        PrefabUtility.InstantiatePrefab(audioPrefab);

        // create environment simple ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(6,1,6);
        ground.name = "AA_Ground";

        // create spawn points parent
        GameObject spParent = new GameObject("SpawnPoints");
        for (int i = 0; i < 6; i++)
        {
            GameObject sp = new GameObject("SpawnPoint_" + i);
            sp.transform.SetParent(spParent.transform);
            float angle = i * Mathf.PI * 2f / 6f;
            sp.transform.position = new Vector3(Mathf.Cos(angle) * 8f, 0.5f, Mathf.Sin(angle) * 8f);
        }

        // enemy spawner
        GameObject spawnerGO = new GameObject("EnemySpawner");
        var spawner = spawnerGO.AddComponent<EnemySpawner>();
        spawner.enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(enemyPath);
        spawner.spawnPoints = new Transform[spParent.transform.childCount];
        for (int i = 0; i < spParent.transform.childCount; i++) spawner.spawnPoints[i] = spParent.transform.GetChild(i);
        spawner.maxEnemies = 6;
        spawner.spawnInterval = 3f;

        // mission system
        GameObject missionGO = new GameObject("MissionSystem");
        var missionSys = missionGO.AddComponent<MissionSystem>();
        missionSys.missions.Add(new Mission { id = "mission_intro", title = "Escape the Camp", description = "Find a way out." });
        missionSys.missions.Add(new Mission { id = "mission_clear", title = "Clear the Enemies", description = "Eliminate 5 enemies." });
        missionSys.missions.Add(new Mission { id = "mission_find", title = "Find the Key", description = "Locate the hidden key." });

        // mission manager
        GameObject mm = new GameObject("MissionManager");
        var missionManager = mm.AddComponent<MissionManager>();
        missionManager.missionSystem = missionSys;

        // mission tracker UI - instantiate HUD prefab and wire
        var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(hudPath);
        var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
        var tracker = spawnedPlayer.AddComponent<MissionTrackerUI>();
        // Wire tracker to the HUD texts
        var hudManager = hudInstance.GetComponent<HUDManager>();
        if (hudManager != null)
        {
            var textChildren = hudInstance.GetComponentsInChildren<Text>();
            if (textChildren.Length >= 2)
            {
                var ht = textChildren[0];
                var mt = textChildren[1];
                // assign to tracker UI via MissionTrackerUI fields
                var trackerUIObj = new GameObject("MissionTrackerUIHolder");
                var trackerUI = trackerUIObj.AddComponent<MissionTrackerUI>();
                trackerUI.titleText = mt; // using mission text as title for simplicity
                trackerUI.descText = ht;
                trackerUI.container = hudInstance;
                missionManager.trackerUI = trackerUI;
            }
        }

        // add main camera if not present
        if (Camera.main == null)
        {
            GameObject cam = new GameObject("Main Camera");
            var camera = cam.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0, 6, -10);
            cam.transform.LookAt(Vector3.zero);
        }

        // save scene
        string scenePath = "Assets/Scenes/AA_TestScene.unity";
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("AA setup complete — prefabs, weapon and test scene created. Open Assets/Scenes/AA_TestScene.unity and press Play.");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path);
        string newFolder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, newFolder);
    }
}
