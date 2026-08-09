using UnityEngine;

[CreateAssetMenu(menuName = "AA/Weapon")]
public class Weapon : ScriptableObject
{
    public string weaponName = "Pistol";
    public float damage = 10f;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public float projectileSpeed = 50f;

    // integration fields
    public AudioClip shotSFX;
    public float recoilPitch = 2f;
    public float recoilYaw = 0.5f;

    private float lastFire = 0f;

    public void Fire(Vector3 origin, Vector3 direction)
    {
        if (Time.time - lastFire < 1f / fireRate) return;
        lastFire = Time.time;
        if (projectilePrefab != null)
        {
            var p = GameObject.Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));
            var proj = p.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.damage = damage;
                var rb = p.GetComponent<Rigidbody>();
                if (rb == null) rb = p.AddComponent<Rigidbody>();
                rb.velocity = direction.normalized * projectileSpeed;
            }
            GameObject.Destroy(p, 5f);
        }
        else
        {
            // fallback: debug sphere
            GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.transform.position = origin + direction.normalized * 1f;
            var rb = s.AddComponent<Rigidbody>();
            rb.velocity = direction.normalized * projectileSpeed;
            Object.Destroy(s, 5f);
        }
    }
}
