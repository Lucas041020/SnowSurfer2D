using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    [Serializable]
    private class LevelEntry
    {
        [Min(1)] public int levelNumber = 1;

        public Button button;

        public int[] requiredCompleted = Array.Empty<int>();
        public int[] requiredPerfect = Array.Empty<int>();
    }

    [SerializeField]
    private LevelEntry[] levels = Array.Empty<LevelEntry>();

    private void OnEnable()
    {
        Refresh();
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        foreach (LevelEntry entry in levels)
        {
            if (entry == null || entry.levelNumber != levelNumber)
            {
                continue;
            }

            foreach (int required in entry.requiredCompleted)
            {
                if (!CoinProgress.IsCompleted(required))
                {
                    return false;
                }
            }

            foreach (int required in entry.requiredPerfect)
            {
                if (!CoinProgress.IsCompleted(required) ||
                    !CoinProgress.IsPerfect(required))
                {
                    return false;
                }
            }

            return true;
        }

        // Un nivel que no está configurado no puede seleccionarse.
        return false;
    }

    public void Refresh()
    {
        foreach (LevelEntry entry in levels)
        {
            if (entry == null)
            {
                continue;
            }

            if (entry.button == null)
            {
                Debug.LogWarning(
                    $"Falta asignar el botón del nivel {entry.levelNumber}.",
                    this
                );

                continue;
            }

            entry.button.interactable =
                IsLevelUnlocked(entry.levelNumber);
        }
    }

    public IEnumerable<int> GetLevelNumbers()
    {
        foreach (LevelEntry entry in levels)
        {
            if (entry != null)
            {
                yield return entry.levelNumber;
            }
        }
    }
}