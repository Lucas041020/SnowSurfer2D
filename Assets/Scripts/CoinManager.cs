using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField, Min(1)] private int levelNumber = 1;

    [SerializeField] private LevelFlow levelFlow;
    [SerializeField] private Transform coinsRoot;

    [SerializeField] private TMP_Text levelCoinText;
    [SerializeField] private TMP_Text savedCoinText;

    private readonly HashSet<CoinPickup> availableCoins =
        new HashSet<CoinPickup>();

    private bool resultSaved;

    public int LevelNumber => levelNumber;
    public int CollectedCoins { get; private set; }
    public int TotalCoins { get; private set; }
    public bool IsReady { get; private set; }

    private void Awake()
    {
        if (levelFlow == null || coinsRoot == null)
        {
            Debug.LogError(
                "Asigna LevelFlow y Coins Root en CoinManager.",
                this
            );

            enabled = false;
            return;
        }

        CoinPickup[] coins =
            coinsRoot.GetComponentsInChildren<CoinPickup>();

        foreach (CoinPickup coin in coins)
        {
            availableCoins.Add(coin);
            coin.Initialize(this);
        }

        TotalCoins = availableCoins.Count;
        IsReady = true;

        RefreshUI();
    }

    public bool TryCollect(CoinPickup coin)
    {
        if (!IsReady ||
            !levelFlow.IsPlaying ||
            resultSaved)
        {
            return false;
        }

        // Solo acepta monedas registradas y todavía disponibles.
        if (!availableCoins.Remove(coin))
        {
            return false;
        }

        CollectedCoins++;
        RefreshUI();

        return true;
    }

    public void SaveCompletedRun()
    {
        if (!IsReady ||
            resultSaved ||
            levelFlow.State != LevelState.Completed)
        {
            return;
        }

        resultSaved = true;

        CoinProgress.SaveCompletedLevel(
            levelNumber,
            CollectedCoins,
            TotalCoins
        );

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (levelCoinText != null)
        {
            levelCoinText.text =
                $"Monedas: {CollectedCoins} / {TotalCoins}";
        }

        if (savedCoinText != null)
        {
            savedCoinText.text =
                $"Guardadas: {CoinProgress.TotalSavedCoins}";
        }
    }
}
