using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class OpcionesLeslieDia3 : MonoBehaviour
{
    public DialogueManager3 dialogo;
    public GameObject panelOpciones;
    public Button[] botonesOpciones;  // <-- Aquí asignas los botones que representan las opciones

    [Header("Sprites de Leslie")]
    public GameObject leslieGritando;
    public GameObject leslieControlado;
    public GameObject leslieDibujando;

    [Header("Lucy")]
    public GameObject lucyDialogando;

    [Header("Texto final")]
    public GameObject panelTextoFinal;
    public TMP_Text textoFinal;

    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("Audio")]
    public AudioSource audioEfectos;
    public AudioClip sonidoGrito;
    public AudioClip sonidoRespirar;
    public AudioClip sonidoDibujo;
    public AudioClip sonidoOpciones;  // Sonido que se reproduce al mostrar cada opción

    [Header("Audio historia")]
    public AudioSource audioHistoria;
    public AudioClip audioMaquinaEscribir;

    private string historiaFinal = "";
    private bool historiaMostrada = false;

    void Start()
    {
        if (pantallaNegra != null)
        {
            pantallaNegra.color = new Color(0f, 0f, 0f, 0f);
            pantallaNegra.gameObject.SetActive(false);
        }

        // Asegúrate de ocultar las opciones y botones al inicio
        panelOpciones.SetActive(false);
        foreach (var btn in botonesOpciones)
            btn.gameObject.SetActive(false);
    }

    // Método para mostrar las opciones con sonido y aparición secuencial
    public void MostrarOpcionesConSonido()
    {
        Debug.Log("Se llamó a MostrarOpcionesConSonido()");
        panelOpciones.SetActive(true);
        StartCoroutine(MostrarBotonesProgresivamente());
    }


    IEnumerator MostrarBotonesProgresivamente()
    {
        Debug.Log($"Hay {botonesOpciones.Length} botones para mostrar.");

        foreach (var boton in botonesOpciones)
        {
            Debug.Log("Activando botón: " + boton.name);
            boton.gameObject.SetActive(true);
            if (audioEfectos != null && sonidoOpciones != null)
            {
                audioEfectos.PlayOneShot(sonidoOpciones);
            }
            yield return new WaitForSeconds(0.3f);
        }
    }


    // ───────────────────────────── OPCIONES ─────────────────────────────

    public void OpcionGritar()
    {
        audioEfectos.PlayOneShot(sonidoGrito);
        // Ajusta los valores de estado aquí
        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 8, 0, 100);
        GameState.Instance.relacionConLucy -= 5;
        GameState.Instance.relacionConJoseph -= 5;
        GameState.Instance.relacionConAlec -= 5;
        GameState.Instance.relacionConCatherine -= 5;
        GameState.Instance.actuóViolentamente = true;

        panelOpciones.SetActive(false);
        MostrarSoloLeslie(leslieGritando);

        historiaFinal = "No puedo dejar de escucharlos... ¿Qué mierda me sucede?... ¿Por qué siento sus ojos clavados en mi? Ya basta, basta, basta, basta...";

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(FinalizarConHistoria(historiaFinal));
        };
        dialogo.OnDialogoTerminado += alTerminar;
        dialogo.MostrarDialogo("Leslie Fisher", "¡CÁLLENSE TODOS!");
    }

    public void OpcionContenerse()
    {
        audioEfectos.PlayOneShot(sonidoRespirar);
        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura + 3, 0, 100);
        GameState.Instance.relacionConLucy = Mathf.Clamp(GameState.Instance.relacionConLucy + 2, -100, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLeslie(leslieControlado);

        historiaFinal = "Contuve el grito que me quemaba la garganta. No fue valentía, fue miedo. Pero en ese silencio tenso, Lucy me miró con algo que parecía comprensión. Y eso bastó.";

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(FinalizarConHistoria(historiaFinal));
        };
        dialogo.OnDialogoTerminado += alTerminar;
        dialogo.MostrarDialogo("Leslie Fisher", "(Respira... respira... No hagas nada de lo que te arrepientas.)");
    }

    public void OpcionDibujar()
    {
        audioEfectos.PlayOneShot(sonidoDibujo);
        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 5, 0, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLeslie(leslieDibujando);

        historiaFinal = "No sé si fue el ruido, la presión o solo mi cabeza... Pero... por un instante, todo pareció quebrarse. No podía distinguir si estaba en el taller o dentro de mí mismo. Solo... dibujé.";

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(FinalizarConHistoria(historiaFinal));
        };
        dialogo.OnDialogoTerminado += alTerminar;
        dialogo.MostrarDialogo("Leslie Fisher", "(Un ojo... rojo. ¿Por qué estoy dibujando esto?)");
    }

    // ───────────────────────────── FINAL Y TRANSICIÓN ─────────────────────────────

    IEnumerator FinalizarConHistoria(string historia)
    {
        if (historiaMostrada) yield break;
        historiaMostrada = true;

        yield return FadeOutParaCambioDeEscena();
        panelTextoFinal.SetActive(true);
        yield return FadeIn();

        yield return StartCoroutine(EscribirHistoria(historia));

        yield return new WaitUntil(() => !Input.GetMouseButton(0));
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

        yield return FadeOutParaCambioDeEscena();
        SceneManager.LoadScene("Dia 4");
    }

    IEnumerator EscribirHistoria(string historia)
    {
        textoFinal.text = "";
        bool saltar = false;

        if (audioHistoria != null && audioMaquinaEscribir != null)
        {
            audioHistoria.clip = audioMaquinaEscribir;
            audioHistoria.loop = true;
            audioHistoria.Play();
        }

        StartCoroutine(EscucharClic(() => saltar = true));

        for (int i = 0; i < historia.Length; i++)
        {
            if (saltar)
            {
                textoFinal.text = historia;
                break;
            }

            textoFinal.text += historia[i];
            yield return new WaitForSeconds(0.03f);
        }

        if (audioHistoria != null)
        {
            audioHistoria.Stop();
            audioHistoria.loop = false;
        }
    }

    IEnumerator FadeOutParaCambioDeEscena()
    {
        yield return FadeVisual(0f, 1f);
        MostrarSoloLeslie(null);
        dialogo.Ocultar();
    }

    IEnumerator FadeIn()
    {
        yield return FadeVisual(1f, 0f);
    }

    IEnumerator FadeVisual(float from, float to)
    {
        pantallaNegra.transform.SetAsLastSibling(); // Forzar que quede al frente
        pantallaNegra.gameObject.SetActive(true);
        Debug.Log($"[Fade] De {from} a {to}");

        Color color = pantallaNegra.color;
        float t = 0f;

        while (t < duracionFade)
        {
            float a = Mathf.Lerp(from, to, t / duracionFade);
            pantallaNegra.color = new Color(color.r, color.g, color.b, a);
            t += Time.deltaTime;
            yield return null;
        }

        pantallaNegra.color = new Color(color.r, color.g, color.b, to);

        Debug.Log($"[Fade] Finalizado. Alpha: {pantallaNegra.color.a}");

        if (to == 0f) pantallaNegra.gameObject.SetActive(false);
    }

    IEnumerator EscucharClic(System.Action onClick)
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

    void MostrarSoloLeslie(GameObject activa)
    {
        if (leslieGritando != null) leslieGritando.SetActive(false);
        if (leslieControlado != null) leslieControlado.SetActive(false);
        if (leslieDibujando != null) leslieDibujando.SetActive(false);

        if (lucyDialogando != null) lucyDialogando.SetActive(false);

        if (activa != null) activa.SetActive(true);
    }
}
