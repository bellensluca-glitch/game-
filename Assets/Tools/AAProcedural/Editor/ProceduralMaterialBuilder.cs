using UnityEngine;
using UnityEditor;

namespace AAProcedural.Editor
{
    public class ProceduralMaterialBuilder : EditorWindow
    {
        private Color albedo = new Color(0.7f,0.7f,0.7f);
        private float metallic = 0.1f;
        private float smoothness = 0.5f;
        private string materialName = "AA_Material";

        [MenuItem("AA/Procedural Material Builder")]
        public static void ShowWindow()
        {
            GetWindow<ProceduralMaterialBuilder>("Procedural Material");
        }

        private void OnGUI()
        {
            GUILayout.Label("PBR Material settings", EditorStyles.boldLabel);
            materialName = EditorGUILayout.TextField("Material name", materialName);
            albedo = EditorGUILayout.ColorField("Albedo", albedo);
            metallic = EditorGUILayout.Slider("Metallic", metallic, 0f, 1f);
            smoothness = EditorGUILayout.Slider("Smoothness", smoothness, 0f, 1f);

            if (GUILayout.Button("Create Material"))
            {
                CreateMaterial();
            }
        }

        public static Material CreateDefaultMaterial(string name, Color albedo, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogWarning("Standard shader not found. Using default shader.");
                shader = Shader.Find("Diffuse");
            }

            Material mat = new Material(shader);
            mat.name = name;
            mat.color = albedo;
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            return mat;
        }

        private void CreateMaterial()
        {
            Material mat = CreateDefaultMaterial(materialName, albedo, metallic, smoothness);
            string path = $"Assets/Tools/AAProcedural/Materials/{materialName}.mat";
            System.IO.Directory.CreateDirectory("Assets/Tools/AAProcedural/Materials");
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = mat;
        }
    }
}
