using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Mission
{
    public string id;
    public string title;
    public string description;
    public bool isComplete;
}

public class MissionSystem : MonoBehaviour
{
    public List<Mission> missions = new List<Mission>();

    private void Start()
    {
        // example mission
        if (missions.Count == 0)
        {
            missions.Add(new Mission { id = "mission_intro", title = "Escape the Camp", description = "Find a way out." });
        }
    }

    public Mission GetMission(string id)
    {
        return missions.Find(m => m.id == id);
    }

    public void CompleteMission(string id)
    {
        var m = GetMission(id);
        if (m != null) { m.isComplete = true; Debug.Log($"Mission {m.title} complete."); }
    }
}
