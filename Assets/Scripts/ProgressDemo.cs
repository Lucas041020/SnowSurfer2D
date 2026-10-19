using UnityEngine;

public class ProgressDemo : MonoBehaviour
{
    [SerializeField] private LevelSelector levelSelector;

    [SerializeField, Min(0)]
    private int savedCoins;

    [SerializeField, Min(1)]
    private int levelNumber = 1;

    [SerializeField]
    private bool completed = true;

    [SerializeField, Min(0)]
    private int collectedCoins;

    [SerializeField, Min(0)]
    private int totalCoins;

    [ContextMenu("Aplicar resultado de demostracion")]
    private void ApplyDemoProgress()
    {
        if (levelSelector == null)
        {
            Debug.LogError("Asigna Level Selector en ProgressDemo.", this);
            return;
        }

        bool applied = CoinProgress.OverwriteLevelProgress(
            levelNumber,
            completed,
            collectedCoins,
            totalCoins
        );

        if (!applied)
        {
            return;
        }

        CoinProgress.SetSavedCoins(savedCoins);
        CoinProgress.Save();

        levelSelector.Refresh();

        Debug.Log(
            $"Resultado aplicado al nivel {levelNumber}. " +
            $"Completado: {CoinProgress.IsCompleted(levelNumber)}. " +
            $"Perfecto: {CoinProgress.IsPerfect(levelNumber)}.",
            this
        );

        foreach (int level in levelSelector.GetLevelNumbers())
        {
            Debug.Log(
                $"Nivel {level}: " +
                (levelSelector.IsLevelUnlocked(level)
                    ? "desbloqueado"
                    : "bloqueado"),
                this
            );
        }
    }

    [ContextMenu("Reiniciar progreso de los niveles configurados")]
    private void ResetSavedProgress()
    {
        if (levelSelector == null)
        {
            Debug.LogError("Asigna Level Selector en ProgressDemo.", this);
            return;
        }

        CoinProgress.ResetProgress(levelSelector.GetLevelNumbers());
        levelSelector.Refresh();

        Debug.Log("Progreso reiniciado.", this);
    }
}