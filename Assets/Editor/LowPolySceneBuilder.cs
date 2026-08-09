using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class LowPolySceneBuilder
{
    const string groundLayerName = "Ground";

    [MenuItem("LowPoly/Setup Firewatch Demo")]
    public static void SetupScene()
    {
        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MainScene";

        // Ensure folders exist
        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        System.IO.Directory.CreateDirectory("Assets/Materials");
        System.IO.Directory.CreateDirectory("Assets/Scenes");

        // Ensure Ground layer exists
        EnsureLayerExists(groundLayerName);
        int groundLayer = LayerMask.NameToLayer(groundLayerName);

        // Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(10f, 1f, 10f);
        ground.layer = groundLayer;
        var groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(0.13f, 0.45f, 0.13f);
        AssetDatabase.CreateAsset(groundMat, "Assets/Materials/Ground.mat");
        var renderer = ground.GetComponent<Renderer>();
        if (renderer) renderer.sharedMaterial = groundMat;

        // Player
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        Object.DestroyImmediate(player.GetComponent<Collider>());
        var controller = player.AddComponent<CharacterController>();
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);

        // GroundCheck
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0f, -0.9f, 0f);

        // Camera as child
        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        Camera cam = camGO.AddComponent<Camera>();
        camGO.transform.SetParent(player.transform);
        camGO.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        camGO.transform.localRotation = Quaternion.identity;

        // Add MouseLook to camera
        var mouseLook = camGO.AddComponent<MouseLook>();
        mouseLook.playerBody = player.transform;

        // Add PlayerController to player
        var pc = player.AddComponent<PlayerController>();
        pc.groundCheck = groundCheck.transform;
        pc.groundMask = 1 << groundLayer;

        // Create a simple tree prefab (Cylinder trunk + Sphere foliage)
        GameObject treeRoot = new GameObject("TreePrefab");
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(treeRoot.transform);
        trunk.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        trunk.transform.localScale = new Vector3(0.2f, 0.6f, 0.2f);
        var trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.45f, 0.25f, 0.13f);
        AssetDatabase.CreateAsset(trunkMat, "Assets/Materials/Trunk.mat");
        trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;

        GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliage.name = "Foliage";
        foliage.transform.SetParent(treeRoot.transform);
        foliage.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        foliage.transform.localScale = new Vector3(1f, 1f, 1f);
        var leafMat = new Material(Shader.Find("Standard"));
        leafMat.color = new Color(0.11f, 0.6f, 0.16f);
        AssetDatabase.CreateAsset(leafMat, "Assets/Materials/Leaf.mat");
        foliage.GetComponent<Renderer>().sharedMaterial = leafMat;

        // Save tree prefab
        string treePath = "Assets/Prefabs/TreePrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(treeRoot, treePath);
        GameObject treePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(treePath);
        Object.DestroyImmediate(treeRoot);

        // Create rock prefab (scaled sphere)
        GameObject rockRoot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rockRoot.name = "RockPrefab";
        rockRoot.transform.localScale = new Vector3(1f, 0.6f, 1.2f);
        var rockMat = new Material(Shader.Find("Standard"));
        rockMat.color = new Color(0.4f, 0.36f, 0.33f);
        AssetDatabase.CreateAsset(rockMat, "Assets/Materials/Rock.mat");
        rockRoot.GetComponent<Renderer>().sharedMaterial = rockMat;
        string rockPath = "Assets/Prefabs/RockPrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(rockRoot, rockPath);
        GameObject rockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(rockPath);
        Object.DestroyImmediate(rockRoot);

        // Create collectable prefab
        GameObject collectRoot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        collectRoot.name = "CollectablePrefab";
        collectRoot.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        var collectMat = new Material(Shader.Find("Standard"));
        collectMat.color = new Color(1f, 0.85f, 0.1f);
        AssetDatabase.CreateAsset(collectMat, "Assets/Materials/Collect.mat");
        collectRoot.GetComponent<Renderer>().sharedMaterial = collectMat;
        // make trigger collider
        var col = collectRoot.GetComponent<Collider>();
        col.isTrigger = true;
        collectRoot.AddComponent<Collectable>();
        string collectPath = "Assets/Prefabs/CollectablePrefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(collectRoot, collectPath);
        GameObject collectPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(collectPath);
        Object.DestroyImmediate(collectRoot);

        // Environment spawner
        GameObject environment = new GameObject("Environment");
        var spawner = environment.AddComponent<LowPolySpawner>();
        spawner.prefabs = new List<GameObject> { treePrefab, rockPrefab };
        spawner.spawnCount = 80;
        spawner.radius = 45f;
        spawner.groundMask = 1 << groundLayer;

        // Place player at origin
        player.transform.position = new Vector3(0f, 1f, 0f);

        // GameManager and HUD
        GameObject gm = new GameObject("GameManager");
        var gameManager = gm.AddComponent<GameManager>();
        gameManager.totalCollectables = 5;

        // Canvas and UI
        GameObject canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Collect Text
        GameObject collectTextGO = new GameObject("CollectText");
        collectTextGO.transform.SetParent(canvasGO.transform);
        var collectText = collectTextGO.AddComponent<Text>();
        collectText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        collectText.fontSize = 24;
        collectText.alignment = TextAnchor.UpperLeft;
        collectText.rectTransform.anchorMin = new Vector2(0f, 1f);
        collectText.rectTransform.anchorMax = new Vector2(0f, 1f);
        collectText.rectTransform.pivot = new Vector2(0f, 1f);
        collectText.rectTransform.anchoredPosition = new Vector2(10f, -10f);
        collectText.text = "Notities: 0/" + gameManager.totalCollectables;

        // Message Text
        GameObject messageTextGO = new GameObject("MessageText");
        messageTextGO.transform.SetParent(canvasGO.transform);
        var messageText = messageTextGO.AddComponent<Text>();
        messageText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        messageText.fontSize = 36;
        messageText.alignment = TextAnchor.MiddleCenter;
        messageText.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        messageText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        messageText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        messageText.rectTransform.anchoredPosition = new Vector2(0f, -50f);
        messageText.text = "";

        // HUDController
        var hud = canvasGO.AddComponent<HUDController>();
        hud.collectText = collectText;
        hud.messageText = messageText;
        gameManager.hud = hud;

        // Spawn a few collectables manually
        for (int i = 0; i < gameManager.totalCollectables; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-10f, 10f), 1f, Random.Range(-10f, 10f));
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(collectPrefab);
            item.transform.position = pos;
        }

        // Save scene
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene.unity");
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("LowPoly Demo", "Scene created and saved as Assets/Scenes/MainScene.unity. Open it in the Editor and press Play.", "OK");
    }

    static void EnsureLayerExists(string layerName)
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layersProp = tagManager.FindProperty("layers");
        // check if layer exists
        for (int i = 0; i < layersProp.arraySize; i++)
        {
            var element = layersProp.GetArrayElementAtIndex(i);
            if (element != null && element.stringValue == layerName) return;
        }
        // find first empty slot from index 8 to 31
        for (int j = 8; j < layersProp.arraySize; j++)
        {
            var layer = layersProp.GetArrayElementAtIndex(j);
            if (string.IsNullOrEmpty(layer.stringValue))
            {
                layer.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }
    }
}
