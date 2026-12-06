using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditosController : MonoBehaviour
{
    [Header("Scroll")]
    public ScrollRect scrollRect;
    public float velocidadScroll = 10f;
    public float retrasoInicial = 1f;
    public float retrasoFinal = 2f;

    [Header("UI y sonido")]
    public Button botonVolver;
    public AudioSource audioFuente;
    public AudioClip sonidoBoton;

    [Header("Transición")]
    public Image pantallaNegra;
    public float duracionFade = 1.5f;

    private void Start()
    {
        scrollRect.verticalNormalizedPosition = 1f; // Parte desde arriba
        botonVolver.gameObject.SetActive(false);    // Ocultar botón al inicio
        botonVolver.onClick.AddListener(VolverAlMenu);
        StartCoroutine(FadeIn());
        StartCoroutine(ScrollCreditos());
    }

    IEnumerator ScrollCreditos()
    {
        yield return new WaitForSeconds(retrasoInicial);

        while (scrollRect.verticalNormalizedPosition > 0f)
        {
            scrollRect.verticalNormalizedPosition -= Time.deltaTime / velocidadScroll;
            yield return null;
        }

        scrollRect.verticalNormalizedPosition = 0f;
        scrollRect.enabled = false;

        yield return new WaitForSeconds(retrasoFinal);
        botonVolver.gameObject.SetActive(true);
    }

    public void VolverAlMenu()
    {
        if (audioFuente && sonidoBoton)
            audioFuente.PlayOneShot(sonidoBoton);

        botonVolver.interactable = false; // Evita doble clic
        StartCoroutine(FadeOutAndLoad("MenuScene")); // Cambia por el nombre real
    }

    IEnumerator FadeIn()
    {
        pantallaNegra.gameObject.SetActive(true);
        Color color = pantallaNegra.color;
        color.a = 1f;
        pantallaNegra.color = color;

        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, t / duracionFade);
            pantallaNegra.color = color;
            yield return null;
        }

        color.a = 0f;
        pantallaNegra.color = color;
        pantallaNegra.gameObject.SetActive(false);
    }

    IEnumerator FadeOutAndLoad(string nombreEscena)
    {
        pantallaNegra.gameObject.SetActive(true);
        Color color = pantallaNegra.color;
        color.a = 0f;
        pantallaNegra.color = color;

        float t = 0f;
        while (t < duracionFade)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, t / duracionFade);
            pantallaNegra.color = color;
            yield return null;
        }

        SceneManager.LoadScene(nombreEscena);
    }
}
