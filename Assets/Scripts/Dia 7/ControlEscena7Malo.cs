using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;

public class ControlEscena7Malo : MonoBehaviour
{
    [Header("Transicion visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("UI")]
    public GameObject cajaTexto;

    [Header("Dialogo")]
    public DialogueManager2 dialogo;

    [Header("Fondos")]
    public GameObject FondoSalon;
    public GameObject FondoBusInte;
    public GameObject FondoTabla;

    [Header("Personajes")]
    public GameObject LeslieNeutro;
    public GameObject LesliePerturbado;
    public GameObject LucyPerturbada;
    public GameObject LucyNeutra;
    public GameObject Sombra;

    [Header("Texto Final")]
    public TMP_Text textoHistoria;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoOpciones;
    public AudioClip sonidoSeleccion;
    public AudioSource audioHistoria;
    public AudioClip audioCompletoMaquina;

    private bool dialogoTerminado = false;

    private GameObject personajeActual = null;

    void Start()
    {
        pantallaNegra.gameObject.SetActive(true);
        cajaTexto.SetActive(false);

        OcultarTodosPersonajes();

        dialogo.OnDialogoTerminado += DialogoFinalizado;

        StartCoroutine(IniciarEscena());
    }

    void DialogoFinalizado()
    {
        dialogoTerminado = true;
    }

    IEnumerator IniciarEscena()
    {
        // Fade-in inicial (pantalla negra a transparente)
        float tiempo = 0f;
        Color colorInicial = pantallaNegra.color;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.gameObject.SetActive(false);

        cajaTexto.SetActive(true);

        // Diálogos con personajes, usando MostrarPersonaje y MostrarSombra

        MostrarPersonaje(LucyNeutra);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "Estas despierto temprano.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarPersonaje(LeslieNeutro);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "No dormi... ¿Lucy?");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Lucy Miller)", "Eres una carga, Leslie.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Joseph Fisher)", "Nunca fuiste normal.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Catherine Días)", "¿Por qué no desapareces de una vez?");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Tom Herrera)", "Das lástima.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Profesor George)", "Siempre supe que algo estaba mal contigo.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Alec Davis)", "¿De verdad pensaste que éramos amigos?");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarPersonaje(LesliePerturbado);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "Basta... por favor...");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarPersonaje(LesliePerturbado);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "¡Dejenme solo!.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Lucy Miller)", "Esto nunca terminara");
        yield return new WaitUntil(() => dialogoTerminado);

        // Comienza fade out, personajes y cajaTexto siguen visibles
        yield return StartCoroutine(FadeOut(duracionFade));

        // Ahora que la pantalla está negra, ocultar personajes y cajaTexto
        OcultarTodosPersonajes();
        cajaTexto.SetActive(false);

        // Cambiar fondo
        FondoSalon.SetActive(false);
        FondoBusInte.SetActive(true);

        // Fade in pantalla negra a transparente
        yield return StartCoroutine(FadeIn(duracionFade));

        cajaTexto.SetActive(true);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Profesor George)", "Jajajaja");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Alec Davis)", "Jajajaja");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarSombra();
        dialogoTerminado = false;
        dialogo.MostrarDialogo("(Lucy Miller)", "Patetico.");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarPersonaje(LucyPerturbada);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "Leslie que estas ha.....");
        yield return new WaitUntil(() => dialogoTerminado);

        // Final con historia
        yield return StartCoroutine(FinalizarConHistoria(
            "Sin pensarlo y antes de que nadie pudiera reaccionar, Leslie se lanzó contra el conductor, provocando que este perdiera el control del autobús. El vehículo se salió de la carretera, causando un accidente fatal para toda la clase.."
        ));
    }

    private void MostrarPersonaje(GameObject personaje)
    {
        if (personajeActual != null)
            personajeActual.SetActive(false);

        personaje.SetActive(true);
        personajeActual = personaje;

        // Si activas un personaje, desactiva Sombra para que no tape
        if (personaje != Sombra)
        {
            Sombra.SetActive(false);
        }
    }

    private void MostrarSombra()
    {
        if (personajeActual != null)
            personajeActual.SetActive(false);

        Sombra.SetActive(true);
        personajeActual = null; // porque no hay personaje principal activo
    }

    private void OcultarTodosPersonajes()
    {
        LeslieNeutro.SetActive(false);
        LesliePerturbado.SetActive(false);
        LucyPerturbada.SetActive(false);
        LucyNeutra.SetActive(false);
        Sombra.SetActive(false);
        personajeActual = null;
    }

    IEnumerator FadeOut(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);

        float tiempo = 0f;
        Color color = pantallaNegra.color;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            color.a = Mathf.Clamp01(tiempo / duracion);
            pantallaNegra.color = color;
            yield return null;
        }
        pantallaNegra.color = new Color(color.r, color.g, color.b, 1f);
    }

    IEnumerator FadeIn(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        float tiempo = duracion;
        Color color = pantallaNegra.color;
        while (tiempo > 0)
        {
            tiempo -= Time.deltaTime;
            color.a = Mathf.Clamp01(tiempo / duracion);
            pantallaNegra.color = color;
            yield return null;
        }
        pantallaNegra.gameObject.SetActive(false);
    }

    IEnumerator FinalizarConHistoria(string historia)
    {
        yield return StartCoroutine(FadeOut(duracionFade));

        FondoBusInte.SetActive(false);
        FondoTabla.SetActive(true);

        yield return StartCoroutine(FadeIn(duracionFade));
        yield return StartCoroutine(EscribirHistoria(historia));

        yield return StartCoroutine(FadeOut(duracionFade));
        SceneManager.LoadScene("FinalMalo");
    }

    IEnumerator EscribirHistoria(string historia)
    {
        if (textoHistoria == null)
        {
            Debug.LogError("❌ textoHistoria no está asignado en el inspector.");
            yield break;
        }

        textoHistoria.text = "";
        bool saltar = false;

        if (audioHistoria != null && audioCompletoMaquina != null)
        {
            audioHistoria.clip = audioCompletoMaquina;
            audioHistoria.loop = true;
            audioHistoria.volume = 1f;
            audioHistoria.Play();
        }
        else
        {
            Debug.LogWarning("⚠️ audioHistoria o audioCompletoMaquina no asignados.");
        }

        StartCoroutine(EscucharClic(() => saltar = true));

        for (int i = 0; i < historia.Length; i++)
        {
            if (saltar)
            {
                textoHistoria.text = historia;
                break;
            }

            textoHistoria.text = historia.Substring(0, i + 1);
            yield return new WaitForSeconds(0.025f);
        }

        if (audioHistoria != null)
        {
            audioHistoria.Stop();
            audioHistoria.loop = false;
        }

        while (Input.GetMouseButton(0))
            yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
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

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
