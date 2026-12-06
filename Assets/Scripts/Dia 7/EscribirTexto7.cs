using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscribirTexto7 : MonoBehaviour
{
    public TextMeshProUGUI cuadroTexto;
    public float velocidadEscritura = 1f;
    public float pausaDespuesDeDia = 0.1f;
    public float esperaAntesDeTransicion = 1.5f;
    public CanvasGroup pantallaNegra;
    public float duracionFade = 1f;

    public AudioSource sonidoTeclas;
    public AudioClip sonidoMaquinaEscribir;

    void Start()
    {
        StartCoroutine(EscribirConPausa());
    }

    IEnumerator EscribirConPausa()
    {
        string parte1 = "Día 7:";
        string parte2 = " \"Delirio\"";

        cuadroTexto.text = "";

        yield return StartCoroutine(EscribirTextoLetraPorLetra(parte1));
        yield return new WaitForSeconds(pausaDespuesDeDia);
        yield return StartCoroutine(EscribirTextoLetraPorLetra(parte2));

        yield return new WaitForSeconds(esperaAntesDeTransicion);
        yield return StartCoroutine(FadeOut());

        // Aquí se decide qué escena cargar
        int cordura = GameState.Instance != null ? GameState.Instance.cordura : 100;

        if (cordura >= 51)
        {
            SceneManager.LoadScene("EscenaDia7(FinalBueno)");
        }
        else
        {
            SceneManager.LoadScene("EscenaDia7(FinalMalo)");
        }
    }

    IEnumerator EscribirTextoLetraPorLetra(string texto)
    {
        foreach (char letra in texto)
        {
            cuadroTexto.text += letra;
            ReproducirSonido();
            yield return new WaitForSeconds(velocidadEscritura);
        }
    }

    void ReproducirSonido()
    {
        if (sonidoTeclas != null && sonidoMaquinaEscribir != null)
        {
            sonidoTeclas.PlayOneShot(sonidoMaquinaEscribir);
        }
    }

    IEnumerator FadeOut()
    {
        float t = 0;
        while (t < duracionFade)
        {
            t += Time.unscaledDeltaTime;
            float suavizado = Mathf.SmoothStep(0, 1, t / duracionFade);
            pantallaNegra.alpha = suavizado;
            yield return null;
        }
    }
}
