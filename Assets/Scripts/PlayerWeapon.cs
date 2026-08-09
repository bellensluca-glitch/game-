using UnityEngine;

/// <summary>
/// Component attached to the player that handles firing a Weapon ScriptableObject and integrating recoil, audio and projectile damage assignment.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerWeapon : MonoBehaviour
{
    public Transform muzzleTransform; // optional: where projectiles spawn from
    public Weapon defaultWeapon;
    public WeaponRecoil recoil;

    void Awake()
    {
        if (recoil == null) recoil = GetComponent<WeaponRecoil>();
        if (muzzleTransform == null) muzzleTransform = transform; // fallback to player origin
    }

    public void Fire(Weapon weapon)
    {
        if (weapon == null) weapon = defaultWeapon;
        if (weapon == null) return;

        // rate limiting is handled inside Weapon.Fire
        Vector3 origin = muzzleTransform.position + muzzleTransform.forward * 0.6f;
        Vector3 dir = muzzleTransform.forward;

        // spawn projectile
        if (weapon.projectilePrefab != null)
        {
            var p = Instantiate(weapon.projectilePrefab, origin, Quaternion.LookRotation(dir));
            var proj = p.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.damage = weapon.damage;
            }
            var rb = p.GetComponent<Rigidbody>();
            if (rb == null) rb = p.AddComponent<Rigidbody>();
            rb.velocity = dir.normalized * weapon.projectileSpeed;
        }
        else
        {
            weapon.Fire(origin, dir);
        }

        // play shot sound
        if (weapon.shotSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(weapon.shotSFX);
        }

        // trigger recoil on player camera
        if (recoil != null)
        {
            recoil.TriggerRecoil(weapon.recoilPitch, weapon.recoilYaw);
        }
    }
}
