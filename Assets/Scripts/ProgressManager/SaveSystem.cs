using UnityEngine;
using System.IO;

public static class SaveSystem
{
    private static string savePath => Application.persistentDataPath + "/save.json";

    public static void Save(PlayerProgressData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public static PlayerProgressData Load()
    {
        if (!File.Exists(savePath))
            return new PlayerProgressData();

        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<PlayerProgressData>(json);
    }
}
