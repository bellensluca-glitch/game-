using UnityEngine;
using UnityEditor;

namespace AAProcedural.Editor
{
    public class PropGenerator : EditorWindow
    {
        private Material defaultMat;

        [MenuItem("AA/Prop Generator")]
        public static void ShowWindow()
        {
            GetWindow<PropGenerator>("Prop Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Simple prop generator for tables/crates", EditorStyles.boldLabel);
            defaultMat = (Material)EditorGUILayout.ObjectField("Default material", defaultMat, typeof(Material), false);
            if (GUILayout.Button("Create Crate")) CreateCrate();
            if (GUILayout.Button("Create Table")) CreateTable();
        }

        private void CreateCrate()
        {
            GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "AA_Crate";
            crate.transform.localScale = new Vector3(1,1,1);
            if (defaultMat != null) crate.GetComponent<MeshRenderer>().sharedMaterial = defaultMat;
            Undo.RegisterCreatedObjectUndo(crate, "Create Crate");
            Selection.activeGameObject = crate;
        }

        private void CreateTable()
        {
            GameObject table = new GameObject("AA_Table");
            GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.transform.parent = table.transform;
            top.transform.localScale = new Vector3(2,0.1f,1);
            top.transform.localPosition = new Vector3(0,0.5f,0);
            for (int i=0;i<4;i++)
            {
                GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.transform.parent = table.transform;
                leg.transform.localScale = new Vector3(0.1f,0.5f,0.1f);
                leg.transform.localPosition = new Vector3((i<2? -0.9f:0.9f),0.25f,(i%2==0? -0.45f:0.45f));
            }
            if (defaultMat != null)
            {
                foreach (MeshRenderer mr in table.GetComponentsInChildren<MeshRenderer>()) mr.sharedMaterial = defaultMat;
            }
            Undo.RegisterCreatedObjectUndo(table, "Create Table");
            Selection.activeGameObject = table;
        }
    }
}
