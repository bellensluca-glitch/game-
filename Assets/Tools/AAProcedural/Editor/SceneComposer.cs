using UnityEngine;
using UnityEditor;

namespace AAProcedural.Editor
{
    public class SceneComposer : EditorWindow
    {
        private int rows = 3;
        private int cols = 3;
        private float spacing = 8f;
        private Material houseMaterial;

        [MenuItem("AA/Scene Composer")]
        public static void ShowWindow()
        {
            GetWindow<SceneComposer>("Scene Composer");
        }

        private void OnGUI()
        {
            GUILayout.Label("Simple scene composer (grid of houses)", EditorStyles.boldLabel);
            rows = EditorGUILayout.IntField("Rows", rows);
            cols = EditorGUILayout.IntField("Cols", cols);
            spacing = EditorGUILayout.FloatField("Spacing", spacing);
            houseMaterial = (Material)EditorGUILayout.ObjectField("House material", houseMaterial, typeof(Material), false);

            if (GUILayout.Button("Compose Scene"))
            {
                Compose();
            }
        }

        private void Compose()
        {
            GameObject parent = new GameObject("AA_ComposedScene");
            for (int r=0;r<rows;r++)
            {
                for (int c=0;c<cols;c++)
                {
                    // call ModularHouseGenerator functionality inline to avoid cross-dep
                    GameObject house = new GameObject($"AA_House_{r}_{c}");
                    house.transform.parent = parent.transform;
                    house.transform.position = new Vector3(r * spacing, 0, c * spacing);

                    // make simple box house
                    GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    body.transform.parent = house.transform;
                    body.transform.localScale = new Vector3(6,3,6);
                    body.transform.localPosition = new Vector3(0,1.5f,0);
                    if (houseMaterial != null) body.GetComponent<MeshRenderer>().sharedMaterial = houseMaterial;
                }
            }
            Selection.activeGameObject = parent;
            Undo.RegisterCreatedObjectUndo(parent, "Compose AA Scene");
        }
    }
}
