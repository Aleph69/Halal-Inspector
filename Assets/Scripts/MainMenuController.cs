using System.Collections;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;   // Title + Start button
    public CanvasGroup blurOverlay;    // Dimmed/blurred background Image with CanvasGroup
    public GameObject movementUI;      // Your MovementUi (hidden while on title screen)
    public float fadeDuration = 0.6f;

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        movementUI.SetActive(false);

        if (blurOverlay != null)
        {
            blurOverlay.gameObject.SetActive(true);
            blurOverlay.alpha = 1f;
        }
    }

    public void OnStartClicked()
    {
        StartCoroutine(FadeOutAndPlay());
    }

    IEnumerator FadeOutAndPlay()
    {
        mainMenuPanel.SetActive(false);

        if (blurOverlay != null)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                blurOverlay.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
                yield return null;
            }
            blurOverlay.gameObject.SetActive(false);
        }

        movementUI.SetActive(true);
    }
}