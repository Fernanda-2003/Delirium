using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class Intro : MonoBehaviour
{
    [Header("Elementos UI")]
    public GameObject panelIntro;
    public TMP_Text textoIntro;
    public Button botonComenzar;
    public Image pantallaNegra;

    [Header("Audios")]
    public AudioSource audioEscritura;
    public AudioClip sonidoMaquina;
    public AudioClip sonidoBoton;

    [Header("Texto de introducción")]
    [TextArea(5, 10)]
    public string[] parrafos;

    public float velocidadEscritura = 0.03f;

    void Start()
    {
        botonComenzar.gameObject.SetActive(false);
        pantallaNegra.color = new Color(0, 0, 0, 1);
        StartCoroutine(MostrarIntro());
        botonComenzar.onClick.AddListener(() => StartCoroutine(CerrarIntro()));
    }

    IEnumerator MostrarIntro()
    {
        yield return FadeIn(1.5f);
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < parrafos.Length; i++)
        {
            yield return EscribirTexto(parrafos[i]);

            // Solo pedir clic si no es el último párrafo
            if (i < parrafos.Length - 1)
            {
                yield return EsperarClic();
            }
        }

        // Mostrar botón directamente después del último párrafo
        botonComenzar.gameObject.SetActive(true);
    }

    IEnumerator EscribirTexto(string parrafo)
    {
        textoIntro.text = "";

        if (audioEscritura && sonidoMaquina)
        {
            audioEscritura.clip = sonidoMaquina;
            audioEscritura.loop = true;
            audioEscritura.Play();
        }

        for (int i = 0; i < parrafo.Length; i++)
        {
            if (Input.GetMouseButtonDown(0))
            {
                textoIntro.text = parrafo;
                break;
            }

            textoIntro.text += parrafo[i];
            yield return new WaitForSeconds(velocidadEscritura);
        }

        audioEscritura.Stop();
    }

    IEnumerator EsperarClic()
    {
        while (!Input.GetMouseButtonDown(0))
        {
            yield return null;
        }

        yield return new WaitUntil(() => !Input.GetMouseButton(0));
    }

    IEnumerator CerrarIntro()
    {
        botonComenzar.interactable = false;

        if (audioEscritura && sonidoBoton)
            audioEscritura.PlayOneShot(sonidoBoton);

        yield return FadeOut(1.5f);

        SceneManager.LoadScene("Dia 1"); // Asegúrate de que el nombre coincida
    }

    IEnumerator FadeIn(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        float t = 0f;
        while (t < duracion)
        {
            float a = 1f - (t / duracion);
            pantallaNegra.color = new Color(0, 0, 0, a);
            t += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.color = new Color(0, 0, 0, 0);
        pantallaNegra.gameObject.SetActive(false);
    }

    IEnumerator FadeOut(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        float t = 0f;
        while (t < duracion)
        {
            float a = t / duracion;
            pantallaNegra.color = new Color(0, 0, 0, a);
            t += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.color = new Color(0, 0, 0, 1);
    }
}
