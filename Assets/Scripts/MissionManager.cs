using UnityEngine;

/// <summary>
/// Mission manager that hooks MissionSystem and MissionTrackerUI to centralize mission flow.
/// Place this in scene and assign MissionSystem and MissionTrackerUI.
/// </summary>
public class MissionManager : MonoBehaviour
{
    public MissionSystem missionSystem;
    public MissionTrackerUI trackerUI;

    void Start()
    {
        if (missionSystem == null) missionSystem = FindObjectOfType<MissionSystem>();
        if (trackerUI == null) trackerUI = FindObjectOfType<MissionTrackerUI>();

        // show the first mission if present
        if (missionSystem != null && missionSystem.missions.Count > 0)
        {
            trackerUI.SetMission(missionSystem.missions[0]);
        }
    }

    public void ActivateMission(string id)
    {
        if (missionSystem == null) return;
        var m = missionSystem.GetMission(id);
        if (m != null && trackerUI != null) trackerUI.SetMission(m);
    }

    public void CompleteMission(string id)
    {
        if (missionSystem == null) return;
        missionSystem.CompleteMission(id);
        if (trackerUI != null) trackerUI.CompleteMission();
    }
}
