using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpcionesLeslieDia4 : MonoBehaviour
{
    public DialogueManager2 dialogo;
    public GameObject panelOpciones;

    [Header("Fondos")]
    public GameObject FondoBosque;
    public GameObject FondoCabaña;
    public GameObject FondoPrincipal;
    public GameObject FondoTabla;
    public GameObject FondoFoto;

    [Header("Sprites en Canvas")]
    public GameObject LucyTriste;
    public GameObject LucyFeliz;
    public GameObject LucyNeutra;
    public GameObject AlecAsustado;
    public GameObject AlecNeutral;
    public GameObject LeslieConfundido;
    public GameObject LeslieNeutro;
    public GameObject LeslieAsustado;
    public GameObject LeslieTriste;
    public GameObject Sombra;
    public GameObject JosephPreocupado;
    public GameObject TomNeutro;
    public GameObject CatherineNeutra;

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

    public void OpcionExistir()
    {
        MostrarSoloLucy(null);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 3, 0, 100);
        GameState.Instance.relacionConLucy = Mathf.Clamp(GameState.Instance.relacionConLucy + 4, -100, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(LucyNeutra);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(OpcionHablar());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Lucy Miller", "Eso... fue honesto. Me alegra que lo compartieras.");
    }

    public void OpcionPaso()
    {
        MostrarSoloLucy(null);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura + 1, 0, 100);
        GameState.Instance.relacionConCatherine = Mathf.Clamp(GameState.Instance.relacionConCatherine - 2, -100, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(CatherineNeutra);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(OpcionEvadir());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Catherine Díaz", "Tal vez sea lo mejor.");
    }

    public void OpcionSilencio()
    {
        MostrarSoloLucy(null);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 1, 0, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(LucyTriste);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(OpcionCallado());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Lucy Miller", "Leslie...");
    }

    // ---------------- TRANSICIONES Y DIÁLOGOS ----------------

    IEnumerator OpcionHablar()
    {
        MostrarSoloLucy(LeslieConfundido);
        dialogo.MostrarDialogo("Leslie Fisher", "...Solo quería que alguien lo supiera.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(TomNeutro);
        dialogo.MostrarDialogo("Tom Harris", "Hey, eso fue valiente. No muchos lo habrían dicho.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "No estás solo, Leslie.");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "Lucy se acercó un poco más, como si su presencia pudiera borrar parte de la oscuridad que lo consumía. El resto del grupo mantuvo el silencio, no por incomodidad, sino por respeto.\nLas chispas de la fogata bailaban entre ellos, y por primera vez, Leslie sintió que sus palabras no se perdían en el vacío.\nTal vez, esa noche, alguien realmente lo había escuchado."
        ));
    }

    IEnumerator OpcionEvadir()
    {
        MostrarSoloLucy(LeslieNeutro);
        dialogo.MostrarDialogo("Leslie Fisher", "No tengo nada que decir.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(CatherineNeutra);
        dialogo.MostrarDialogo("Catherine", "Seguro. Aunque dudo que eso haya cambiado alguna vez.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(TomNeutro);
        dialogo.MostrarDialogo("Tom Harris", "Catherine, basta. No ayuda en nada hablar así.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "Leslie... si alguna vez necesitas hablar, yo sí quiero escucharte.");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "Las palabras de Catherine cortaron más profundo de lo que Leslie quiso mostrar. Tom intentó mediar, y Lucy trató de suavizar el golpe, pero el daño ya estaba hecho.\nLeslie bajó la cabeza. No porque no tuviera nada que decir... sino porque ya nadie esperaba que hablara."
        ));
    }

    IEnumerator OpcionCallado()
    {
        MostrarSoloLucy(TomNeutro);
        dialogo.MostrarDialogo("Tom Harris", "A veces... no decir nada también dice mucho.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "...No tienes que forzarte. Sabes que estoy aquí.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieTriste);
        dialogo.MostrarDialogo("Leslie Fisher", "...Gracias.");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria(
            "El fuego crujió con suavidad, llenando el silencio que Leslie había dejado. Nadie lo presionó, pero su silencio se sintió más denso que cualquier palabra dicha esa noche.\nLas miradas se desviaron y la conversación continuó por otros rumbos. Sin embargo, en algún rincón del grupo, quedó la sensación de que Leslie tenía algo que necesitaba decir... y que no pudo."
        ));
    }

    // ---------------- FUNCIONES AUXILIARES ----------------

    void MostrarSoloLucy(GameObject activa)
    {
        LucyTriste.SetActive(false);
        LucyFeliz.SetActive(false);
        LucyNeutra.SetActive(false);
        AlecAsustado.SetActive(false);
        AlecNeutral.SetActive(false);
        LeslieConfundido.SetActive(false);
        LeslieNeutro.SetActive(false);
        LeslieTriste.SetActive(false);
        LeslieAsustado.SetActive(false);
        Sombra.SetActive(false);
        JosephPreocupado.SetActive(false);
        TomNeutro.SetActive(false);
        CatherineNeutra.SetActive(false);
        GameObject.Find("Lucy Neutra")?.SetActive(false);

        if (activa != null)
            activa.SetActive(true);
    }

    IEnumerator FadeOut(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        MostrarSoloLucy(null);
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
        yield return FadeOut(duracionFade);

        FondoBosque.SetActive(false);
        FondoCabaña.SetActive(false);
        FondoPrincipal.SetActive(false);
        FondoTabla.SetActive(true);

        yield return FadeIn(duracionFade);
        yield return StartCoroutine(EscribirHistoria(historia));

        yield return FadeOut(duracionFade);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Dia 5");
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
            yield return new WaitForSeconds(0.035f);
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
