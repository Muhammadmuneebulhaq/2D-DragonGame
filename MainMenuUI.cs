using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public TMP_Text welcomeText;
    public TMP_Text highScoreText;
    public string sceneToLoad = "Level1";

    void Start()
    {
        if (welcomeText != null) welcomeText.text = "Dragon's Dungeon";
        UpdateHighScoreDisplay();
    }

    public void UpdateHighScoreDisplay()
    {
        if (highScoreText == null) return;
        if (ScoreManager.Instance != null)
        {
            highScoreText.text = "High Score: " + ScoreManager.Instance.highScore.ToString();
        }
        else
        {
            // Fallback: read directly from PlayerPrefs so the main menu can show the saved high score
            int saved = PlayerPrefs.GetInt(ScoreManager.HighScoreKey, 0);
            highScoreText.text = saved.ToString();
        }
    }

    // Called by the Play button
    public void OnPlayPressed()
    {
        // Ensure the highest score is saved before leaving menu (defensive)
        if (ScoreManager.Instance != null) ScoreManager.Instance.UpdateHighScoreIfNeeded();
        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
        
    }
}
