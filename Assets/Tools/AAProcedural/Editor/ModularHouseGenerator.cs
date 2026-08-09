using UnityEngine;
using UnityEditor;

namespace AAProcedural.Editor
{
    public class ModularHouseGenerator : EditorWindow
    {
        private int width = 6;
        private int depth = 6;
        private float wallHeight = 3f;
        private Material wallMaterial;
        private string parentName = "AA_House";

        [MenuItem("AA/Modular House Generator")]
        public static void ShowWindow()
        {
            GetWindow<ModularHouseGenerator>("Modular House Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("House settings", EditorStyles.boldLabel);
            width = EditorGUILayout.IntField("Width (modules)", width);
            depth = EditorGUILayout.IntField("Depth (modules)", depth);
            wallHeight = EditorGUILayout.FloatField("Wall height", wallHeight);
            wallMaterial = (Material)EditorGUILayout.ObjectField("Wall material", wallMaterial, typeof(Material), false);
            parentName = EditorGUILayout.TextField("Parent name", parentName);

            if (GUILayout.Button("Generate House"))
            {
                GenerateHouse();
            }

            if (GUILayout.Button("Clear Houses (AA_)") )
            {
                ClearAutoHouses();
            }
        }

        private void GenerateHouse()
        {
            GameObject parent = new GameObject(parentName);
            Undo.RegisterCreatedObjectUndo(parent, "Create AA House");

            float moduleSize = 1f;
            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < depth; z++)
                {
                    bool isWall = (x == 0 || z == 0 || x == width - 1 || z == depth - 1);
                    if (isWall)
                    {
                        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        wall.transform.parent = parent.transform;
                        wall.transform.localScale = new Vector3(moduleSize, wallHeight, moduleSize);
                        wall.transform.position = new Vector3(x * moduleSize, wallHeight / 2f, z * moduleSize);
                        wall.name = $"Wall_{x}_{z}";
                        if (wallMaterial != null)
                        {
                            var mr = wall.GetComponent<MeshRenderer>();
                            mr.sharedMaterial = wallMaterial;
                        }
                    }
                    else
                    {
                        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        floor.transform.parent = parent.transform;
                        floor.transform.localScale = new Vector3(moduleSize, 0.05f, moduleSize);
                        floor.transform.position = new Vector3(x * moduleSize, 0f, z * moduleSize);
                        floor.name = $"Floor_{x}_{z}";
                    }
                }
            }

            // simple roof
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.parent = parent.transform;
            roof.transform.localScale = new Vector3(width * moduleSize + 0.2f, 0.1f, depth * moduleSize + 0.2f);
            roof.transform.position = new Vector3((width - 1) * moduleSize / 2f, wallHeight + 0.05f, (depth - 1) * moduleSize / 2f);
            roof.name = "Roof";
            if (wallMaterial != null) roof.GetComponent<MeshRenderer>().sharedMaterial = wallMaterial;

            Selection.activeGameObject = parent;
        }

        private void ClearAutoHouses()
        {
            var objs = GameObject.FindObjectsOfType<GameObject>();
            int removed = 0;
            foreach (var go in objs)
            {
                if (go.name.StartsWith("AA_House") || go.name == parentName)
                {
                    Undo.DestroyObjectImmediate(go);
                    removed++;
                }
            }
            Debug.Log($"Removed {removed} AA houses/objects.");
        }
    }
}
