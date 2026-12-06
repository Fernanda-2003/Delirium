using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControlEscena1Parte2 : MonoBehaviour
{
    [Header("Transición visual inicial")]
    public Image pantallaNegraInicial;
    public float duracionFade = 2f;

    [Header("Diálogo")]
    public DialogueManager dialogo;

    [Header("Sprites de Personajes")]
    public GameObject profGeorgeShouting;
    public GameObject profGeorgeNormal;
    public GameObject josephReacciona;
    public GameObject leslieMolesto;
    public GameObject josephSaluda;
    public GameObject alecNeutral;

    [Header("Transición narrativa")]
    public Image pantallaNegraNarrativa;

    [Header("Fondo y Texto Narrativa")]
    public GameObject fondoTexto;        // Contiene Image de fondo y TMP_Text
    public TMP_Text textoFondo;
    public AudioSource audioNarrativa;   // Sonido de tipeo
    public AudioClip sonidoNarrativa;
    public float velocidadNarrativa = 0.05f;

    private bool dialogoTerminado;

    void Start()
    {
        // Mostrar pantalla negra inicial opaca
        pantallaNegraInicial.gameObject.SetActive(true);
        SetAlpha(pantallaNegraInicial, 1f);
        pantallaNegraNarrativa.gameObject.SetActive(false);

        // Ocultar otros elementos
        profGeorgeShouting.SetActive(false);
        profGeorgeNormal.SetActive(false);
        josephReacciona.SetActive(false);
        leslieMolesto.SetActive(false);
        josephSaluda.SetActive(false);
        alecNeutral.SetActive(false);
        fondoTexto.SetActive(false);

        dialogo.OnDialogoTerminado += OnDialogoCompletado;
        StartCoroutine(RunSequence());
    }

    IEnumerator RunSequence()
    {
        // Fade-in inicial: 1->0
        yield return FadeAlpha(pantallaNegraInicial, 1f, 0f, duracionFade);
        pantallaNegraInicial.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.3f);

        // 1) Profesor George
        profGeorgeShouting.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Profesor George", "¡Rápido, bajen y tomen sus cosas! ¡Esto no es un paseo en el parque! Las habitaciones están divididas. Varones con varones. Damas, en el otro pabellón. ¡Sin excepciones!"));
        profGeorgeShouting.SetActive(false);

        // 2) Joseph
        josephReacciona.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Joseph Fisher", "¡Qué suerte! dejó de llover."));
        josephReacciona.SetActive(false);

        // 3) Leslie
        leslieMolesto.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Leslie Fisher", "Que desagradable, Tom y Catherine están de melosos de nuevo"));
        leslieMolesto.SetActive(false);

        // 4) Joseph->Alec
        josephSaluda.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Joseph Fisher", "*Percatándose de la presencia de Alec a su lado* ¡Hola, Alec!"));
        josephSaluda.SetActive(false);

        // 5) Alec Ignora
        alecNeutral.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Alec Davis", "*Alec lo mira y lo ignora*"));
        alecNeutral.SetActive(false);

        // 6) George normal
        profGeorgeNormal.SetActive(true);
        yield return StartCoroutine(EsperarDialogo("Profesor George", "Bien jóvenes, síganme, les mostraré sus habitaciones para que desempaquen..."));

        // 7) Fade-out narrativa prep: 0->1
        pantallaNegraNarrativa.gameObject.SetActive(true);
        SetAlpha(pantallaNegraNarrativa, 0f);
        yield return FadeAlpha(pantallaNegraNarrativa, 0f, 1f, duracionFade);

        // 8) Activar fondoTexto durante negro
        fondoTexto.SetActive(true);

        // 9) Fade-in narrativa: 1->0
        yield return FadeAlpha(pantallaNegraNarrativa, 1f, 0f, duracionFade);
        pantallaNegraNarrativa.gameObject.SetActive(false);

        // 10) Escribir narrativa con clicks
        yield return StartCoroutine(ShowNarrative(
            "Ese primer día no fue la gran cosa, estábamos todos cansados por el largo viaje, así que el Profesor George decidió que nos instalemos en nuestras habitaciones y las actividades se realizarían mañana por la tarde."));

        // 11) Fade-out final y carga escena
        pantallaNegraNarrativa.gameObject.SetActive(true);
        SetAlpha(pantallaNegraNarrativa, 0f);
        yield return FadeAlpha(pantallaNegraNarrativa, 0f, 1f, duracionFade);
        SceneManager.LoadScene("Dia 2");
    }

    IEnumerator EsperarDialogo(string nombre, string texto)
    {
        dialogoTerminado = false;
        dialogo.MostrarDialogo(nombre, texto);
        yield return new WaitUntil(() => dialogoTerminado);
    }

    void OnDialogoCompletado() => dialogoTerminado = true;

    IEnumerator ShowNarrative(string texto)
    {
        textoFondo.text = string.Empty;

        if (audioNarrativa && sonidoNarrativa)
        {
            audioNarrativa.clip = sonidoNarrativa;
            audioNarrativa.loop = true;
            audioNarrativa.Play();
        }

        bool saltarEscritura = false;

        // Corrutina paralela que detecta clic durante escritura
        StartCoroutine(DetectarClic(() => saltarEscritura = true));

        for (int i = 0; i < texto.Length; i++)
        {
            if (saltarEscritura)
            {
                textoFondo.text = texto;
                break;
            }

            textoFondo.text += texto[i];
            yield return new WaitForSeconds(velocidadNarrativa);
        }

        if (audioNarrativa && audioNarrativa.isPlaying)
            audioNarrativa.Stop();

        // Esperar a que el botón del mouse se suelte (para evitar detectar el clic que saltó la escritura)
        yield return new WaitUntil(() => !Input.GetMouseButton(0));

        // Ahora sí, esperar el próximo clic para avanzar
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
    }


    IEnumerator DetectarClic(System.Action onClick)
    {
        while (true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                onClick?.Invoke();
                yield break;
            }
            yield return null;
        }
    }



    IEnumerator FadeAlpha(Image img, float from, float to, float duration)
    {
        float elapsed = 0f;
        Color c = img.color;
        while (elapsed < duration)
        {
            float a = Mathf.Lerp(from, to, elapsed / duration);
            img.color = new Color(c.r, c.g, c.b, a);
            elapsed += Time.deltaTime;
            yield return null;
        }
        img.color = new Color(c.r, c.g, c.b, to);
    }

    void SetAlpha(Image img, float a)
    {
        var c = img.color;
        img.color = new Color(c.r, c.g, c.b, a);
    }
}
