using UnityEngine;

/// <summary>
/// Minimalist minimap follow camera helper. Attach to an orthographic camera placed above the level.
/// The camera should be set to orthographic and culling mask set to only the layers you want on the minimap.
/// You can set rotationFollow = true to rotate the map with the player.
/// </summary>
[ExecuteAlways]
public class MinimapFollow : MonoBehaviour
{
    public Transform player;
    public float height = 50f;
    public bool rotationFollow = false;

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 p = player.position;
        transform.position = new Vector3(p.x, height, p.z);
        if (rotationFollow)
        {
            transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}
