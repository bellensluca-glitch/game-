using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int totalCollectables = 5;
    int collected = 0;
    public HUDController hud;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateHUD();
    }

    public void CollectItem(Collectable c)
    {
        collected++;
        UpdateHUD();
        if (collected >= totalCollectables) OnAllCollected();
    }

    void UpdateHUD()
    {
        if (hud) hud.UpdateCollectText(collected, totalCollectables);
    }

    void OnAllCollected()
    {
        Debug.Log("Alle notities gevonden!");
        if (hud) hud.ShowWinMessage("Alle notities gevonden!");
    }
}
