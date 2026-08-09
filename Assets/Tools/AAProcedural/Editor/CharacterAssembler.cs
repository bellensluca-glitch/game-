using UnityEngine;
using UnityEditor;

namespace AAProcedural.Editor
{
    public class CharacterAssembler : EditorWindow
    {
        private Material skinMaterial;
        private Material clothMaterial;

        [MenuItem("AA/Character Assembler")]
        public static void ShowWindow()
        {
            GetWindow<CharacterAssembler>("Character Assembler");
        }

        private void OnGUI()
        {
            GUILayout.Label("Modular character (placeholder)", EditorStyles.boldLabel);
            skinMaterial = (Material)EditorGUILayout.ObjectField("Skin material", skinMaterial, typeof(Material), false);
            clothMaterial = (Material)EditorGUILayout.ObjectField("Cloth material", clothMaterial, typeof(Material), false);

            if (GUILayout.Button("Create Character"))
            {
                CreateCharacter();
            }
        }

        private void CreateCharacter()
        {
            GameObject root = new GameObject("AA_Character_JackEllis");

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.parent = root.transform;
            body.transform.localPosition = Vector3.zero;

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.parent = root.transform;
            head.transform.localPosition = new Vector3(0,1.2f,0);
            head.transform.localScale = Vector3.one * 0.5f;

            // assign materials
            if (skinMaterial != null)
            {
                var mr = body.GetComponent<MeshRenderer>();
                mr.sharedMaterial = skinMaterial;
                head.GetComponent<MeshRenderer>().sharedMaterial = skinMaterial;
            }
            if (clothMaterial != null)
            {
                // add simple vest
                GameObject vest = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vest.name = "Vest";
                vest.transform.parent = root.transform;
                vest.transform.localScale = new Vector3(0.9f,0.9f,0.5f);
                vest.transform.localPosition = new Vector3(0,0.5f,0);
                vest.GetComponent<MeshRenderer>().sharedMaterial = clothMaterial;
            }

            // add simple placeholder components
            root.AddComponent<CharacterPlaceholder>();

            Undo.RegisterCreatedObjectUndo(root, "Create Character");
            Selection.activeGameObject = root;
        }
    }

    public class CharacterPlaceholder : MonoBehaviour { }
}
