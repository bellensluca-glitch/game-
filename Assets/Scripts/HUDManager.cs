using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Minimal HUD manager: displays crosshair, health and active mission.
/// Assign references in the inspector.
/// </summary>
public class HUDManager : MonoBehaviour
{
    public Text healthText;
    public Text missionTitleText;
    public Image crosshair;

    private float playerHealth = 100f;

    void Start()
    {
        UpdateHealth(playerHealth);
        if (missionTitleText != null) missionTitleText.text = "";
    }

    public void UpdateHealth(float health)
    {
        playerHealth = health;
        if (healthText != null) healthText.text = $"HP: {Mathf.CeilToInt(playerHealth)}";
    }

    public void SetActiveMission(string title)
    {
        if (missionTitleText != null) missionTitleText.text = title ?? "";
    }
}
