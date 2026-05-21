using UnityEngine;

// Collectable with named types and configurable coin values.
public class Collectable : MonoBehaviour
{
    public enum CollectableType { Apple, Banana, Cherry, Kiwi, Custom }

    [Tooltip("Type of the collectable. Choosing a type sets a default coin value.")]
    public CollectableType type = CollectableType.Apple;

    [Tooltip("How many coins this collectable awards. If zero the value for the selected type will be used.")]
    public int coinValue = 0;

    [Tooltip("Optional icon/sprite for editor preview or UI.")]
    public Sprite icon;

    [Tooltip("Deactivate instead of destroying when collected (recommended for pooling).")]
    public bool deactivateOnCollect = true;
    public AudioClip eat;

    // Defaults for each type
    private void ResetDefaults()
    {
        switch (type)
        {
            case CollectableType.Apple:
                coinValue = 1;
                break;
            case CollectableType.Banana:
                coinValue = 2;
                break;
            case CollectableType.Cherry:
                coinValue = 5;
                break;
            case CollectableType.Kiwi:
                coinValue = 10;
                break;
            case CollectableType.Custom:
            default:
                if (coinValue == 0) coinValue = 1;
                break;
        }
    }

    // When editing in the inspector, ensure reasonable defaults
    private void OnValidate()
    {
        // if designer changed type and coinValue left at 0, apply default
        if (coinValue == 0)
        {
            ResetDefaults();
        }
    }

    private void Start()
    {
        // ensure sensible runtime value (in case designer left 0)
        if (coinValue == 0) ResetDefaults();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddCoins(coinValue);
            }
            AudioSource.PlayClipAtPoint(eat, transform.position);
            if (deactivateOnCollect)
                gameObject.SetActive(false);
            else
                Destroy(gameObject);
        }
    }
}
