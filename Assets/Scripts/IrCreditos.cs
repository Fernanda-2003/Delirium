using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class IrCreditos : MonoBehaviour
{
    [Header("Escena a cargar")]
    public string Creditos = "Creditos"; // Cambia por el nombre exacto de tu escena de créditos

    [Header("Fade")]
    public Image pantallaNegra;       // Imagen de fade (debe cubrir toda la pantalla)
    public float duracionFade = 1.5f;

    [Header("Audio")]
    public AudioSource audioFuente;
    public AudioClip sonidoBoton;

    // Este método se llamará desde el botón
    public void CargarCreditos()
    {
        if (audioFuente != null && sonidoBoton != null)
            audioFuente.PlayOneShot(sonidoBoton);

        StartCoroutine(FadeOutAndLoad());
    }

    IEnumerator FadeOutAndLoad()
    {
        // Asegúrate de que la pantalla negra esté activa para el fade (sólo se usa durante el fade)
        if (pantallaNegra != null)
        {
            pantallaNegra.gameObject.SetActive(true);
            Color c = pantallaNegra.color;
            c.a = 0f;
            pantallaNegra.color = c;

            float t = 0f;
            while (t < duracionFade)
            {
                t += Time.deltaTime;
                c.a = Mathf.Lerp(0f, 1f, t / duracionFade);
                pantallaNegra.color = c;
                yield return null;
            }
        }
        SceneManager.LoadScene(Creditos);
    }
}
