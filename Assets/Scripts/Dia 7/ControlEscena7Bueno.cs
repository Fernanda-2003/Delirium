using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class ControlEscena7Bueno : MonoBehaviour
{
    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("UI")]
    public GameObject cajaTexto;

    [Header("Diálogo")]
    public DialogueManager2 dialogo;

    [Header("Fondos")]
    public GameObject FondoSalon;
    public GameObject FondoBus;

    [Header("Personajes")]
    public GameObject PGeorgeEnojado;
    public GameObject PGeorgeTriste;
    public GameObject PGeorgePerturbado;
    public GameObject PGeorgeNeutro;
    public GameObject AlecEnojado;
    public GameObject AlecTriste;
    public GameObject AlecPerturbado;
    public GameObject AlecNeutro;
    public GameObject CatherineEnojada;
    public GameObject CatherineTriste;
    public GameObject CatherinePerturbada;
    public GameObject CatherineNeutra;
    public GameObject LeslieIncomodo;
    public GameObject LeslieNeutro;
    public GameObject LeslieTriste;
    public GameObject LesliePerturbado;
    public GameObject LucyEnojada;
    public GameObject LucyTriste;
    public GameObject LucyPerturbada;
    public GameObject LucyNeutra;
    public GameObject JosephEnojado;
    public GameObject JosephTriste;
    public GameObject JosephPerturbado;
    public GameObject JosephNeutro;
    public GameObject TomEnojado;
    public GameObject TomTriste;
    public GameObject TomPerturbado;
    public GameObject TomNeutro;
    public GameObject Sombra;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoOpciones;
    public AudioClip sonidoSeleccion;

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

    private void OcultarTodosPersonajes()
    {
        PGeorgeEnojado.SetActive(false);
        PGeorgeTriste.SetActive(false);
        PGeorgePerturbado.SetActive(false);
        PGeorgeNeutro.SetActive(false);
        AlecEnojado.SetActive(false);
        AlecTriste.SetActive(false);
        AlecPerturbado.SetActive(false);
        AlecNeutro.SetActive(false);
        CatherineEnojada.SetActive(false);
        CatherineTriste.SetActive(false);
        CatherinePerturbada.SetActive(false);
        CatherineNeutra.SetActive(false);
        LeslieIncomodo.SetActive(false);
        LeslieNeutro.SetActive(false);
        LeslieTriste.SetActive(false);
        LesliePerturbado.SetActive(false);
        LucyEnojada.SetActive(false);
        LucyTriste.SetActive(false);
        LucyPerturbada.SetActive(false);
        LucyNeutra.SetActive(false);
        JosephEnojado.SetActive(false);
        JosephTriste.SetActive(false);
        JosephPerturbado.SetActive(false);
        JosephNeutro.SetActive(false);
        TomEnojado.SetActive(false);
        TomTriste.SetActive(false);
        TomPerturbado.SetActive(false);
        TomNeutro.SetActive(false);
        Sombra.SetActive(false);
        personajeActual = null;
    }

    IEnumerator MostrarDialogo(string nombre, string texto, GameObject personaje)
    {
        // Ocultar personaje anterior si existe y es distinto
        if (personajeActual != null && personajeActual != personaje)
        {
            personajeActual.SetActive(false);
        }

        // Mostrar personaje actual
        personaje.SetActive(true);
        personajeActual = personaje;

        dialogoTerminado = false;
        dialogo.MostrarDialogo(nombre, texto);
        yield return new WaitUntil(() => dialogoTerminado);
    }

    IEnumerator IniciarEscena()
    {
        // Fade-in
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

        // Diálogo Final Bueno

        yield return MostrarDialogo("Lucy Miller", "Estás despierto temprano.", LucyNeutra);
        yield return MostrarDialogo("Leslie Fisher", "No dormí mucho.", LeslieNeutro);
        yield return MostrarDialogo("Lucy Miller", "Lo noté. Pensé que esto podría ayudar.", LucyTriste);
        yield return MostrarDialogo("Leslie Fisher", "Gracias.", LeslieNeutro);
        yield return MostrarDialogo("Joseph Fisher", "¿Hay café?", JosephNeutro);
        yield return MostrarDialogo("Lucy Miller", "Ya se acabó.", LucyNeutra);
        yield return MostrarDialogo("Joseph Fisher", "Maldita sea.", JosephTriste);
        yield return MostrarDialogo("Leslie Fisher", "Te levantaste tarde.", LeslieNeutro);
        yield return MostrarDialogo("Joseph Fisher", "No todos nos dedicamos a mirar el cielo como si fuera una revelación.", JosephNeutro);
        yield return MostrarDialogo("Leslie Fisher", "Anoche soñé con un perro gigante que me perseguía. Quizás sí fue una revelación.", LeslieNeutro);
        yield return MostrarDialogo("Lucy Miller", "¿Y ahora qué?", LucyNeutra);
        yield return MostrarDialogo("Joseph Fisher", "Volver, supongo.", JosephNeutro);
        yield return MostrarDialogo("Leslie Fisher", "Sí... supongo que sí.", LeslieNeutro);
        yield return MostrarDialogo("Profesor George", "Muy bien muchachos preparen sus cosas, el autobus ya esta aqui", PGeorgeEnojado);
        yield return MostrarDialogo("Lucy Miller", "Cuando volvamos ¿quieres salir a comer?", LucyPerturbada);
        yield return MostrarDialogo("Leslie Fisher", "No soy muy bueno con las promesas.", LeslieNeutro);
        yield return MostrarDialogo("Lucy Miller", "No te pedí una.", LucyPerturbada);
        yield return MostrarDialogo("Leslie Fisher", "jajaja esta bien. Vamos antes de que el profesor nos moleste", LeslieNeutro);
        yield return MostrarDialogo("Joseph Fisher", "Siempre tan alegre.", JosephNeutro);
        yield return MostrarDialogo("Leslie Fisher", "Hoy sí.", LeslieNeutro);

        // Fade-out para cambiar fondo
        pantallaNegra.gameObject.SetActive(true);
        tiempo = 0f;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }

        // Ocultar personajes y caja texto después del fade
        OcultarTodosPersonajes();
        cajaTexto.SetActive(false);

        // Cambiar fondo
        FondoSalon.SetActive(false);
        FondoBus.SetActive(true);

        // Fade-in
        tiempo = 0f;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }

        pantallaNegra.gameObject.SetActive(false);
        cajaTexto.SetActive(true);

        // Continuar diálogos con nuevo fondo

        yield return MostrarDialogo("Alec Davis", "Leslie ¿tienes un momento?.", AlecNeutro);
        yield return MostrarDialogo("Leslie Fisher", "Si claro.", LeslieNeutro);
        yield return MostrarDialogo("Alec Davis", "Queria pedirte disculpas por como actue ayer en la tarde, nunca quise ponerte en esa sitaucion tan.... estupida. Me alegro poder pasar tiempo contigo y hablar con alguien que me puede entender.", AlecTriste);
        yield return MostrarDialogo("Leslie Fisher", "no te preocupes Alec, pero prometeme que si necesitas hablar de algo me lo diras.", LeslieNeutro);
        yield return MostrarDialogo("Alec Davis", "claro.", AlecNeutro);
        yield return MostrarDialogo("Catherine Días", "Rapido perdedores, o se quieren quedar en este basural.", CatherineNeutra);
        yield return MostrarDialogo("Alec Davis", ".....", AlecEnojado);
        yield return MostrarDialogo("Leslie Fisher", " jajaja Vamos Alec.", LeslieNeutro);

        // Fade-out final
        pantallaNegra.gameObject.SetActive(true);
        tiempo = 0f;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }

        // Ocultar personajes y caja texto antes de cargar la siguiente escena
        OcultarTodosPersonajes();
        cajaTexto.SetActive(false);

        // Cargar escena de créditos o siguiente
        SceneManager.LoadScene("FinalBueno");
    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
