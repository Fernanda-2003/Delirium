using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpcionesLeslieDia5 : MonoBehaviour
{
    public DialogueManager2 dialogo;
    public GameObject panelOpciones;

    [Header("Personajes en Canvas")]
    public GameObject LucyNeutra;
    public GameObject LucyIncomoda;
    public GameObject TomNeutro;
    public GameObject TomIncomodo;
    public GameObject AlecCurioso;
    public GameObject JosephConfundido;
    public GameObject CatherineSarcastica;
    public GameObject CatherineTensa;
    public GameObject LeslieFrio;
    public GameObject LeslieTriste;
    public GameObject LesliePerturbado;
    public GameObject ProfGeorgeMolesto;
    public GameObject Sombra;

    [Header("Fondos")]
    public GameObject FondoSala;
    public GameObject FondoTabla;

    [Header("Texto Final")]
    public TMP_Text textoHistoria;

    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("Sonidos")]
    public AudioSource audioOpciones;
    public AudioClip sonidoAparicionOpcion;
    public AudioClip sonidoSeleccionOpcion;
    public AudioSource audioHistoria;
    public AudioClip audioCompletoMaquina;

    // ---------------- OPCIONES DEL JUGADOR ----------------

    public void OpcionConfrontar()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 6, 0, 100);
        GameState.Instance.relacionConCatherine -= 10;
        GameState.Instance.relacionConTom -= 5;

        panelOpciones.SetActive(false);
        MostrarSolo(LeslieFrio);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(Confrontacion());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Leslie Fisher", "Cierra la boca, Catherine.");
    }

    public void OpcionDefenderse()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura + 2, 0, 100);
        GameState.Instance.relacionConCatherine -= 4;

        panelOpciones.SetActive(false);
        MostrarSolo(LeslieTriste);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(DefensaPasiva());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Leslie Fisher", "Déjame en paz...");
    }

    public void OpcionSonrisa()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 5, 0, 100);
        GameState.Instance.relacionConCatherine -= 6;
        GameState.Instance.relacionConLucy -= 2;

        panelOpciones.SetActive(false);
        MostrarSolo(LesliePerturbado);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(SonrisaPerturbadora());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Leslie Fisher", "*Solo sonrío, sin decir una palabra*");
    }

    // ---------------- DIÁLOGOS POR RAMA ----------------

    IEnumerator Confrontacion()
    {
        MostrarSolo(CatherineTensa);
        dialogo.MostrarDialogo("Catherine Díaz", "¿Perdón? ¿Ahora hablas? Qué milagro.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(LeslieFrio);
        dialogo.MostrarDialogo("Leslie Fisher", "Si te callaras un segundo… te consumiría el vacío que eres.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(TomIncomodo);
        dialogo.MostrarDialogo("Tom Harris", "Hey, ya basta, esto se está yendo al carajo...");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(ProfGeorgeMolesto);
        dialogo.MostrarDialogo("Profesor George", "¡Basta los dos! ¿Qué demonios pasa con ustedes?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "Leslie...");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(AlecCurioso);
        dialogo.MostrarDialogo("Alec Davis", "Eso fue… interesante.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(JosephConfundido);
        dialogo.MostrarDialogo("Joseph Fisher", "No te reconozco…");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "El ambiente se volvió denso, como si el aire se hubiese cortado en dos. Catherine quedó sin palabras, pero la mirada de Tom lo decía todo. Leslie había cruzado una línea... y no todos estaban listos para seguirlo."
        ));
    }

    IEnumerator DefensaPasiva()
    {
        MostrarSolo(CatherineSarcastica);
        dialogo.MostrarDialogo("Catherine Díaz", "¿Eso es todo? Qué predecible.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(TomNeutro);
        dialogo.MostrarDialogo("Tom Harris", "Ya, déjalo tranquila. No tiene gracia.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(ProfGeorgeMolesto);
        dialogo.MostrarDialogo("Profesor George", "No es momento para burlas. Todos deben participar con respeto.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "No tienes que soportar esto...");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(AlecCurioso);
        dialogo.MostrarDialogo("Alec Davis", "Esa voz… está a punto de romperse.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(JosephConfundido);
        dialogo.MostrarDialogo("Joseph Fisher", "Siempre aguantas todo, y eso no es bueno.");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "Catherine sonrió, convencida de haber ganado. Pero el grupo entero no pareció compartir esa alegría. Leslie no había gritado, pero el temblor en su voz era más que suficiente para que todos supieran que algo se estaba quebrando por dentro."
        ));
    }

    IEnumerator SonrisaPerturbadora()
    {
        MostrarSolo(CatherineTensa);
        dialogo.MostrarDialogo("Catherine Díaz", "¿Qué te pasa? ¿Estás loco?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(LesliePerturbado);
        dialogo.MostrarDialogo("Leslie Fisher", "No… pero estoy cerca. Y eso te asusta, ¿no?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(LucyIncomoda);
        dialogo.MostrarDialogo("Lucy Miller", "Leslie… no bromees con eso.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(TomNeutro);
        dialogo.MostrarDialogo("Tom Harris", "Creo que ya fue suficiente.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(ProfGeorgeMolesto);
        dialogo.MostrarDialogo("Profesor George", "Esto no es normal. Leslie, necesito que hables conmigo después.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(AlecCurioso);
        dialogo.MostrarDialogo("Alec Davis", "Finalmente lo dejas salir… Bienvenido.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSolo(JosephConfundido);
        dialogo.MostrarDialogo("Joseph Fisher", "¿Qué estás haciendo…?");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "La sonrisa de Leslie dejó una cicatriz invisible en la habitación. No era ironía, ni burla. Era el reflejo de algo que estaba muy mal. Nadie rió, nadie habló. Y por primera vez, incluso Catherine sintió miedo."
        ));
    }

    // ---------------- FUNCIONES AUXILIARES ----------------

    void MostrarSolo(GameObject activa)
    {
        LucyNeutra.SetActive(false);
        LucyIncomoda.SetActive(false);
        TomNeutro.SetActive(false);
        TomIncomodo.SetActive(false);
        AlecCurioso.SetActive(false);
        JosephConfundido.SetActive(false);
        CatherineSarcastica.SetActive(false);
        CatherineTensa.SetActive(false);
        LeslieFrio.SetActive(false);
        LesliePerturbado.SetActive(false);
        LeslieTriste.SetActive(false);
        ProfGeorgeMolesto.SetActive(false);
        Sombra.SetActive(false);

        if (activa != null)
            activa.SetActive(true);
    }

    IEnumerator FadeOut(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        MostrarSolo(null);
        dialogo.Ocultar();

        float tiempo = 0f;
        Color color = pantallaNegra.color;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            color.a = Mathf.Clamp01(tiempo / duracion);
            pantallaNegra.color = color;
            yield return null;
        }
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

    IEnumerator EsperarDialogo()
    {
        bool terminado = false;
        System.Action callback = () => terminado = true;
        dialogo.OnDialogoTerminado += callback;
        yield return new WaitUntil(() => terminado);
        dialogo.OnDialogoTerminado -= callback;
    }

    IEnumerator FinalizarConHistoria(string historia)
    {
        yield return StartCoroutine(FadeOut(duracionFade));

        FondoSala.SetActive(false);
        FondoTabla.SetActive(true);

        yield return StartCoroutine(FadeIn(duracionFade));
        yield return StartCoroutine(EscribirHistoria(historia));

        yield return StartCoroutine(FadeOut(duracionFade));
        UnityEngine.SceneManagement.SceneManager.LoadScene("Dia 6");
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
}
