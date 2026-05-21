using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameCompleteUI : MonoBehaviour
{
    public TMP_Text currentScoreTextTMP;
    public TMP_Text highScoreTextTMP;
    public Button mainMenuButton;
    public Button nextLevelButton;
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        // Make sure the GameObject and all its parents are active
        gameObject.SetActive(true);
        Transform current = transform;
        while (current != null)
        {
            current.gameObject.SetActive(true);
            current = current.parent;
        }

        // Ensure the canvas is properly configured
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvas.enabled = true;
            canvas.sortingOrder = 999; // Ensure it's on top of other UI elements
        }

        // Ensure the CanvasGroup (if any) is visible and interactive
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        // Bring to front in hierarchy
        transform.SetAsLastSibling();

        // Update score texts
        int currentscore = ScoreManager.Instance != null ? ScoreManager.Instance.coins : 0;
        int high = ScoreManager.Instance != null ? ScoreManager.Instance.highScore : 0;

        if (currentScoreTextTMP != null)
        {
            currentScoreTextTMP.gameObject.SetActive(true);
            currentScoreTextTMP.text = "Score: " + currentscore.ToString();
        }

        if (highScoreTextTMP != null)
        {
            highScoreTextTMP.gameObject.SetActive(true);
            highScoreTextTMP.text = "High: " + high.ToString();
        }

        // Setup buttons
        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(true);
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(() => {
                if (LevelManager.Instance != null)
                    LevelManager.Instance.ResumeGame();
                if (ScoreManager.Instance != null) 
                    ScoreManager.Instance.UpdateHighScoreIfNeeded();
                SceneManager.LoadScene(mainMenuScene);
            });
        }

        if (nextLevelButton != null)
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;

            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                nextLevelButton.gameObject.SetActive(true);
                nextLevelButton.onClick.RemoveAllListeners();
                nextLevelButton.onClick.AddListener(() => {
                    if (LevelManager.Instance != null)
                        LevelManager.Instance.ResumeGame();
                    if (ScoreManager.Instance != null) 
                        ScoreManager.Instance.UpdateHighScoreIfNeeded();
                    SceneManager.LoadScene(nextIndex);
                });
            }
            else
            {
                nextLevelButton.gameObject.SetActive(false);
            }
        }

        // Ensure the RectTransform is positioned correctly
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localScale = Vector3.one;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
