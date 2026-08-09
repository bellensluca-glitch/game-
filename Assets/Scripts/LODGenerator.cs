using UnityEngine;

[RequireComponent(typeof(LODGroup))]
public class LODGenerator : MonoBehaviour
{
    // Simple helper to create 3 LODs from existing renderers
    public void SetupLODs(float[] screenRelativeTransitionHeights = null)
    {
        if (screenRelativeTransitionHeights == null) screenRelativeTransitionHeights = new float[] {0.6f, 0.3f, 0.01f};
        var LODs = new LOD[screenRelativeTransitionHeights.Length];
        var r = GetComponentsInChildren<Renderer>();
        if (r.Length == 0) return;
        for (int i = 0; i < LODs.Length; i++)
        {
            // naive: use same renderers for all LODs (designer should replace meshes)
            LODs[i] = new LOD(screenRelativeTransitionHeights[i], r);
        }
        var group = GetComponent<LODGroup>();
        group.SetLODs(LODs);
        group.RecalculateBounds();
    }
}
