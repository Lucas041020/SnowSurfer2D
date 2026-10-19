using System.Collections.Generic;
using UnityEngine;

public static class CoinProgress
{
    private const string TotalCoinsKey = "Coins.Total";

    private static string LevelKey(int level, string data)
    {
        return $"Coins.Level.{level}.{data}";
    }

    public static int TotalSavedCoins =>
        Mathf.Max(0, PlayerPrefs.GetInt(TotalCoinsKey, 0));

    public static int GetBestCoins(int level)
    {
        return PlayerPrefs.GetInt(LevelKey(level, "BestCoins"), 0);
    }

    public static bool IsCompleted(int level)
    {
        return PlayerPrefs.GetInt(LevelKey(level, "Completed"), 0) == 1;
    }

    public static bool IsPerfect(int level)
    {
        return PlayerPrefs.GetInt(LevelKey(level, "Perfect"), 0) == 1;
    }

    private static bool IsValid(int level, int coins, int total)
    {
        return level > 0 &&
               total >= 0 &&
               coins >= 0 &&
               coins <= total;
    }

    public static void SaveCompletedLevel(
        int level,
        int collectedCoins,
        int totalCoins)
    {
        if (!IsValid(level, collectedCoins, totalCoins))
        {
            Debug.LogError("Los datos del nivel no son válidos.");
            return;
        }

        int savedTotal = (int)System.Math.Min(
            (long)TotalSavedCoins + collectedCoins,
            int.MaxValue
        );

        SetSavedCoins(savedTotal);

        PlayerPrefs.SetInt(LevelKey(level, "Completed"), 1);

        PlayerPrefs.SetInt(
            LevelKey(level, "BestCoins"),
            Mathf.Max(GetBestCoins(level), collectedCoins)
        );

        // En el juego normal, un perfecto conseguido se conserva.
        if (totalCoins > 0 && collectedCoins == totalCoins)
        {
            PlayerPrefs.SetInt(LevelKey(level, "Perfect"), 1);
        }

        Save();
    }

    // Sobrescribe el resultado exacto. Sirve para herramientas
    // como la demostración, incluyendo volver a bloquear niveles.
    public static bool OverwriteLevelProgress(
        int level,
        bool completed,
        int collectedCoins,
        int totalCoins)
    {
        if (!IsValid(level, collectedCoins, totalCoins))
        {
            Debug.LogError("Los datos de demostración no son válidos.");
            return false;
        }

        int savedCoins = completed ? collectedCoins : 0;

        bool perfect =
            completed &&
            totalCoins > 0 &&
            collectedCoins == totalCoins;

        PlayerPrefs.SetInt(
            LevelKey(level, "Completed"), completed ? 1 : 0
        );

        PlayerPrefs.SetInt(LevelKey(level, "BestCoins"), savedCoins);

        PlayerPrefs.SetInt(
            LevelKey(level, "Perfect"), perfect ? 1 : 0
        );

        return true;
    }

    public static void SetSavedCoins(int coins)
    {
        PlayerPrefs.SetInt(TotalCoinsKey, Mathf.Max(0, coins));
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

    public static void ResetProgress(IEnumerable<int> levelNumbers)
    {
        foreach (int level in levelNumbers)
        {
            PlayerPrefs.DeleteKey(LevelKey(level, "Completed"));
            PlayerPrefs.DeleteKey(LevelKey(level, "BestCoins"));
            PlayerPrefs.DeleteKey(LevelKey(level, "Perfect"));
        }

        PlayerPrefs.DeleteKey(TotalCoinsKey);
        PlayerPrefs.DeleteKey("unlockedLevel");

        Save();
    }
}