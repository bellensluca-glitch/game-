using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int slot = 0;
    public Vector3 playerPosition;
}

public static class SaveSystem
{
    public static void Save(SaveData data, int slot = 0)
    {
        string path = Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
        Debug.Log($"Saved to {path}");
    }

    public static SaveData Load(int slot = 0)
    {
        string path = Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
        if (!File.Exists(path)) return null;
        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<SaveData>(json);
    }
}
