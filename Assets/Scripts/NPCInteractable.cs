using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class NPCInteractable : MonoBehaviour
{
    public GameObject promptIcon;
    public bool hideEmoteAfterInteract = true;
    public UnityEvent onInteract;

    private bool playerInRange;
    private bool hasInteracted;

    void Start()
    {
        if (promptIcon != null)
            promptIcon.SetActive(true); // Always visible at start
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && playerInRange)
        {
            if (hideEmoteAfterInteract && hasInteracted)
                return;

            if (hideEmoteAfterInteract)
            {
                hasInteracted = true;
                if (promptIcon != null)
                    promptIcon.SetActive(false); // Disappears after interacting
            }

            onInteract?.Invoke();
        }
    }

    public void ResetInteract()
    {
        hasInteracted = false;
        if (promptIcon != null)
            promptIcon.SetActive(true); // Brings the ! emote back
    }
}