using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashFader : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 1.5f;
    public float waitBeforeFadeOut = 2f;
    public string nextSceneName = "MenuScene"; // Cambia por el nombre exacto de tu menú

    private void Start()
    {
        StartCoroutine(PlaySplash());
    }

    IEnumerator PlaySplash()
    {
        yield return Fade(0f, 1f); // Fade in
        yield return new WaitForSeconds(waitBeforeFadeOut);
        yield return Fade(1f, 0f); // Fade out
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        canvasGroup.alpha = from;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}

