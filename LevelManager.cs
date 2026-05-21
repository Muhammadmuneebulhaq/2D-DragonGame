using UnityEngine;
using UnityEngine.SceneManagement;
using IEnumerator = System.Collections.IEnumerator;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public GameCompleteUI gameCompleteUI;
    public GameObject playerObject;
    private bool isGamePaused;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Time.timeScale = 1f;
        isGamePaused = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset game state when any new scene loads
        Time.timeScale = 1f;
        isGamePaused = false;
        
        // Wait a frame then reset the game state
        StartCoroutine(ResetGameStateAfterLoad());
    }

    private IEnumerator ResetGameStateAfterLoad()
    {
        // Wait for two frames to ensure all objects are initialized
        yield return null;
        yield return null;

        // Find and reset all DragonMovement components in the scene
        DragonMovement[] dragons = FindObjectsOfType<DragonMovement>();
        foreach (var dragon in dragons)
        {
            if (dragon != null)
            {
                dragon.canMove = true;
                if (dragon.animator != null)
                {
                    dragon.animator.SetFloat("Speed", 0f);
                    dragon.animator.SetBool("walk", false);
                    dragon.animator.SetBool("jump", false);
                }
            }
        }

        // Find and initialize UI
        if (gameCompleteUI == null)
            gameCompleteUI = FindObjectOfType<GameCompleteUI>();

        if (gameCompleteUI != null)
            gameCompleteUI.Hide();

        // Ensure time scale is normal
        Time.timeScale = 1f;
    }

    private IEnumerator InitializeUIAfterDelay()
    {
        // Wait for one frame to ensure all objects are properly initialized
        yield return null;

        // Find the UI if not already assigned
        if (gameCompleteUI == null)
            gameCompleteUI = FindObjectOfType<GameCompleteUI>();

        // Make sure it's hidden at start
        if (gameCompleteUI != null)
        {
            gameCompleteUI.Hide();
        }
    }

    public void CompleteLevel()
    {
        GameObject player = playerObject != null ? playerObject : GameObject.FindWithTag("Player");
        if (player != null)
        {
            var dm = player.GetComponent<DragonMovement>();
            if (dm != null)
            {
                dm.canMove = false;
                if (dm.animator != null)
                {
                    dm.animator.SetFloat("Speed", 0f);
                    dm.animator.SetBool("walk", false);
                    dm.animator.SetBool("jump", false);
                }
            }
        }

        if (gameCompleteUI == null)
            gameCompleteUI = FindObjectOfType<GameCompleteUI>();

        if (gameCompleteUI != null)
            gameCompleteUI.Show();

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.UpdateHighScoreIfNeeded();

        isGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        GameObject player = playerObject != null ? playerObject : GameObject.FindWithTag("Player");
        if (player != null)
        {
            var dm = player.GetComponent<DragonMovement>();
            if (dm != null)
            {
                dm.canMove = true;
            }
        }

        if (gameCompleteUI != null)
            gameCompleteUI.Hide();

        isGamePaused = false;
        Time.timeScale = 1f;
    }

    public void ResetPlayer()
    {
        GameObject player = playerObject != null ? playerObject : GameObject.FindWithTag("Player");
        if (player == null) return;

        var dm = player.GetComponent<DragonMovement>();
        if (dm != null)
        {
            if (dm.respawnPoint != null)
                player.transform.position = dm.respawnPoint.transform.position;

            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            dm.canMove = true;
            
            if (dm.animator != null)
            {
                dm.animator.SetFloat("Speed", 0f);
                dm.animator.SetBool("walk", false);
                dm.animator.SetBool("jump", false);
            }
        }

        if (gameCompleteUI != null)
            gameCompleteUI.Hide();
    }
}
