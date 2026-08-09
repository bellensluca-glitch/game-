using UnityEngine;

public class Collectable : MonoBehaviour
{
    public string itemName = "Notitie";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.CollectItem(this);
            Destroy(gameObject);
        }
    }
}
