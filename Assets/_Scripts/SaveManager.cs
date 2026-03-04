using System;
using System.Data;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private static string path = Application.persistentDataPath + "/monster_save.json";

    public MonsterData currentData;

    public static void Save(MonsterData data)
    {
        NotificationUtility.CancelAllNotifications();
        Debug.Log($"Saving Game to {path}");
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);

        int timeUntilHungry = Mathf.RoundToInt(data.hunger) - 28800;
        int timeUntilDirty = Mathf.RoundToInt(data.cleanliness) - 28800;
        int timeUntilBored = Mathf.RoundToInt(data.lastExplore) - 28800;

        string monsterName = data.monsterGivenName.ToLower().FirstCharacterToUpper();

        if (timeUntilHungry > 0 )
        {
            NotificationUtility.ScheduleNotification($"{monsterName} is hungry!", $"It is time to feed {monsterName}!", timeUntilHungry);
        }
        if (timeUntilDirty > 0)
        {
            NotificationUtility.ScheduleNotification($"{monsterName} is dirty!", $"It is time to clean {monsterName}'s pen!", timeUntilDirty);
        }
        if (timeUntilBored > 0)
        {
            NotificationUtility.ScheduleNotification($"{monsterName} is getting restless!", $"Take {monsterName} out exploring!", timeUntilBored);
        }

        NotificationUtility.ScheduleNotification($"{monsterName} is starving!", $"It is time to feed {monsterName}!", Mathf.RoundToInt(data.hunger));
        NotificationUtility.ScheduleNotification($"{monsterName} is filthy!", $"It is time to clean {monsterName}'s pen!", Mathf.RoundToInt(data.cleanliness));
        NotificationUtility.ScheduleNotification($"{monsterName} is bored!", $"Take {monsterName} out exploring!", Mathf.RoundToInt(data.lastExplore));
    }

    public static MonsterData Load()
    {
        Debug.Log("Loading Game...");
        NotificationUtility.ClearAllNotifications();
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<MonsterData>(json);
        }
        return null;
    }

    //private void ApplyIdleTime()
    //{
    //    DateTime now = DateTime.Now;
    //    DateTime lastSaved = currentData.GetLastSavedDateTime();
    //    TimeSpan idleDuration = now - lastSaved;

    //    double secondsAway = idleDuration.TotalSeconds;
    //    currentData.age += (float)secondsAway;
    //    currentData.energy -= (float)secondsAway;
    //    currentData.hunger -= (float)secondsAway;
    //    currentData.cleanliness -= (float)secondsAway;
    //    currentData.lastExplore -= (float)secondsAway;
    //}
}
