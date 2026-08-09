using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;
    public Weapon currentWeapon;

    private CharacterController cc;
    private Camera cam;

    void Start()
    {
        cc = gameObject.GetComponent<CharacterController>();
        if (cc == null) cc = gameObject.AddComponent<CharacterController>();
        cam = Camera.main;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.right * h + transform.forward * v;
        cc.SimpleMove(move * moveSpeed);

        if (Input.GetMouseButtonDown(0) && currentWeapon != null)
        {
            // If PlayerWeapon component exists it handles integration (recoil, sfx, projectiles)
            var pw = GetComponent<PlayerWeapon>();
            if (pw != null)
            {
                pw.Fire(currentWeapon);
            }
            else
            {
                currentWeapon.Fire(transform.position + transform.forward * 1.2f, transform.forward);
            }
        }

        // simple look
        float mx = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * mx * lookSpeed);
    }
}
