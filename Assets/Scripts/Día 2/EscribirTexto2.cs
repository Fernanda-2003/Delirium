using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EscribirTexto2 : MonoBehaviour
{
    public TextMeshProUGUI cuadroTexto;
    public float velocidadEscritura = 1f;
    public float pausaDespuesDeDia = 0.1f;
    public float esperaAntesDeTransicion = 1.5f;
    public CanvasGroup pantallaNegra;
    public float duracionFade = 1f;

    public AudioSource sonidoTeclas; // Asigna aquí el AudioSource "SonidoTeclas"
    public AudioClip sonidoMaquinaEscribir; // Asigna aquí el clip de sonido

    void Start()
    {
        StartCoroutine(EscribirConPausa());
        Destroy(GameObject.Find("MusicaFondo"));

    }

    IEnumerator EscribirConPausa()
    {
        string parte1 = "Día 2:";
        string parte2 = " \"Fotografías\"";

        cuadroTexto.text = "";

        // Escribir parte 1
        yield return StartCoroutine(EscribirTextoLetraPorLetra(parte1));

        yield return new WaitForSeconds(pausaDespuesDeDia);

        // Escribir parte 2
        yield return StartCoroutine(EscribirTextoLetraPorLetra(parte2));

        yield return new WaitForSeconds(esperaAntesDeTransicion);
        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene("Escena1Dia2");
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
