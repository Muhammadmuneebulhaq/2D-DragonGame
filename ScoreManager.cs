using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public int coins = 0;
    public int highScore = 0;
    public const string CoinsKey = "Coins";
    public const string HighScoreKey = "HighScore";
    public event Action<int> OnCoinsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Load()
    {
        coins = 0;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        OnCoinsChanged?.Invoke(coins);
    }

    public void SaveHighScore()
    {
        PlayerPrefs.SetInt(HighScoreKey, highScore);
        PlayerPrefs.Save();
    }

    public void UpdateHighScoreIfNeeded()
    {
        if (coins > highScore)
        {
            highScore = coins;
            SaveHighScore();
        }
    }

    void OnApplicationQuit()
    {
        UpdateHighScoreIfNeeded();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        coins += amount;
        if (coins > highScore)
        {
            highScore = coins;
            SaveHighScore();
        }
        OnCoinsChanged?.Invoke(coins);
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0) return true;
        if (coins >= amount)
        {
            coins -= amount;
            OnCoinsChanged?.Invoke(coins);
            return true;
        }
        return false;
    }
}
