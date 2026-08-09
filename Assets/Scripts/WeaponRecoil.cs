using UnityEngine;

/// <summary>
/// Adds simple recoil to the player camera when firing a weapon.
/// Attach to the Player GameObject which has a Camera as child.
/// Call TriggerRecoil(amount, duration) from your Weapon.Fire() implementation.
/// </summary>
public class WeaponRecoil : MonoBehaviour
{
    public Transform cameraRoot; // assign main camera transform here
    public float recoverSpeed = 6f;

    private Vector3 currentOffset = Vector3.zero;
    private Vector3 targetOffset = Vector3.zero;

    void Awake()
    {
        if (cameraRoot == null && Camera.main != null) cameraRoot = Camera.main.transform;
    }

    void LateUpdate()
    {
        // smooth recover
        currentOffset = Vector3.Lerp(currentOffset, targetOffset, Time.deltaTime * recoverSpeed);
        if (cameraRoot != null)
        {
            cameraRoot.localEulerAngles = currentOffset;
        }
        // move target back to zero
        targetOffset = Vector3.Lerp(targetOffset, Vector3.zero, Time.deltaTime * recoverSpeed * 0.5f);
    }

    public void TriggerRecoil(float pitchDegrees, float yawDegrees = 0f)
    {
        // apply immediate kick
        targetOffset += new Vector3(-pitchDegrees, yawDegrees, 0f);
    }
}
