using UnityEngine;

public class ScoreGoal : MonoBehaviour
{
    public int targetScore = 10;
    private bool completed = false;

    void OnEnable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnCoinsChanged += OnCoinsChanged;
    }

    void OnDisable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnCoinsChanged -= OnCoinsChanged;
    }

    void Start()
    {
        if (ScoreManager.Instance != null && ScoreManager.Instance.coins >= targetScore)
            TriggerComplete();
    }

    void OnCoinsChanged(int newTotal)
    {
        if (!completed && newTotal >= targetScore)
            TriggerComplete();
    }

    void TriggerComplete()
    {
        if (completed) return;
        completed = true;

        if (LevelManager.Instance != null)
            LevelManager.Instance.CompleteLevel();
    }
}
