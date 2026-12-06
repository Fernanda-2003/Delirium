using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpcionesLeslieDia2 : MonoBehaviour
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
    public GameObject LucyFeliz;
    public GameObject LucyNeutra;
    public GameObject AlecAsustado;
    public GameObject AlecNeutral;
    public GameObject LeslieConfundido;
    public GameObject LeslieNeutro;
    public GameObject LeslieAsustado;
    public GameObject Sombra;
    public GameObject JosephPreocupado;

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

    public void OpcionEntrar()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 8, 0, 100);
        GameState.Instance.relacionConLucy = Mathf.Clamp(GameState.Instance.relacionConLucy + 3, -100, 100);
        GameState.Instance.relacionConAlec = Mathf.Clamp(GameState.Instance.relacionConAlec - 3, -100, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(LucyNeutra);
        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(EntrarCabañaSequence());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Lucy Miller", "Esto no da tanto miedo si estamos juntos...");
    }

    public void OpcionNoEntrar()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura + 2, 0, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(LeslieNeutro);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(NoEntrarSequence());
        };
        dialogo.OnDialogoTerminado += alTerminar;
        dialogo.MostrarDialogo("Leslie Fisher", "No.. mejor sigamos caminando");
    }

    public void OpcionSolo()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 15, 0, 100);
        GameState.Instance.relacionConLucy = Mathf.Clamp(GameState.Instance.relacionConLucy - 5, -100, 100);
        GameState.Instance.relacionConAlec = Mathf.Clamp(GameState.Instance.relacionConAlec - 5, -100, 100);

        panelOpciones.SetActive(false);
        MostrarSoloLucy(LeslieConfundido);

        System.Action alTerminar = null;
        alTerminar = () =>
        {
            dialogo.OnDialogoTerminado -= alTerminar;
            StartCoroutine(SoloSequence());
        };
        dialogo.OnDialogoTerminado += alTerminar;

        dialogo.MostrarDialogo("Leslie Fisher", "Quédate aquí. Solo me tomaré un minuto.");
    }

    // ---------------- TRANSICIONES Y DIÁLOGOS ----------------

    IEnumerator EntrarCabañaSequence()
    {
        yield return FadeOutParaCambioDeEscena();
        FondoBosque.SetActive(false);
        FondoCabaña.SetActive(true);
        yield return FadeIn();

        MostrarSoloLucy(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "Ah... solo es una cabaña vieja.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(AlecNeutral);
        dialogo.MostrarDialogo("Alec Davis", "Huele a mierda.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieConfundido);
        dialogo.MostrarDialogo("Leslie Fisher", "¿Qué...?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LucyFeliz);
        dialogo.MostrarDialogo("Lucy Miller", "Leslie… ¿qué estás viendo?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieNeutro);
        dialogo.MostrarDialogo("Leslie Fisher", "No es nada...");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria("Ya en la noche, no pude dejar de pensar en esas viejas fotografías borrosas. La persona en esas fotos me resultaba familiar... Quizá solo sea mi cabeza molestándome otra vez."));
    }

    IEnumerator NoEntrarSequence()
    {
        MostrarSoloLucy(LucyNeutra);
        dialogo.MostrarDialogo("Lucy Miller", "Tal vez sea lo mejor. Se siente raro...");
        yield return StartCoroutine(EsperarDialogo());

        yield return FadeOutParaCambioDeEscena();
        FondoBosque.SetActive(false);
        FondoPrincipal.SetActive(true);
        yield return FadeIn();

        MostrarSoloLucy(JosephPreocupado);
        dialogo.MostrarDialogo("Joseph Fisher", "¡Estaba preocupado, Dios... Leslie... no vuelvan a hacer eso!");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria("Finalmente terminamos el recorrido y volvimos al campamento, pero algo no me dejaba tranquilo. El solo hecho de pensar en esa vieja cabaña abandonada me daba escalofríos."));
    }

    IEnumerator SoloSequence()
    {
        yield return FadeOutParaCambioDeEscena();
        FondoBosque.SetActive(false);
        FondoCabaña.SetActive(true);
        yield return FadeIn();

        MostrarSoloLucy(LeslieConfundido);
        dialogo.MostrarDialogo("Leslie Fisher", "Veamos qué hay en este lugar...");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieConfundido);
        dialogo.MostrarDialogo("Leslie Fisher", "¿Qué es esto?");
        yield return StartCoroutine(EsperarDialogo());

        yield return FadeOutParaCambioDeEscena();
        FondoCabaña.SetActive(false);
        FondoFoto.SetActive(true);
        yield return FadeIn();

        MostrarSoloLucy(LeslieConfundido);
        dialogo.MostrarDialogo("Leslie Fisher", "¿Qué...? Estas fotos… ¡es mi rostro tachado!");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(Sombra);
        dialogo.MostrarDialogo("???", "Leslie...");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieAsustado);
        dialogo.MostrarDialogo("Leslie Fisher", "¡Tengo que salir de aquí!");
        yield return StartCoroutine(EsperarDialogo());

        yield return FadeOutParaCambioDeEscena();
        FondoCabaña.SetActive(false);
        FondoBosque.SetActive(true);
        yield return FadeIn();

        MostrarSoloLucy(LucyFeliz);
        dialogo.MostrarDialogo("Lucy Miller", "¡Leslie! ¿Estás bien?");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(AlecAsustado);
        dialogo.MostrarDialogo("Alec Davis", "Casi me matas de un susto saliendo así.");
        yield return StartCoroutine(EsperarDialogo());

        MostrarSoloLucy(LeslieAsustado);
        dialogo.MostrarDialogo("Leslie Fisher", "Sí... solo... una araña...");
        yield return StartCoroutine(EsperarDialogo());

        yield return StartCoroutine(FinalizarConHistoria("Cuando regresamos a la cabaña, no pude dejar de pensar en qué diablos era esa silueta y por qué estaba yo en esas viejas fotografías. ¿Acaso fue todo parte de mi imaginación?"));
    }

    // ---------------- FUNCIONES AUXILIARES ----------------

    void MostrarSoloLucy(GameObject activa)
    {
        LucyFeliz.SetActive(false);
        LucyNeutra.SetActive(false);
        AlecAsustado.SetActive(false);
        AlecNeutral.SetActive(false);
        LeslieConfundido.SetActive(false);
        LeslieNeutro.SetActive(false);
        LeslieAsustado.SetActive(false);
        Sombra.SetActive(false);
        JosephPreocupado.SetActive(false);
        GameObject.Find("Lucy Neutra")?.SetActive(false);

        if (activa != null)
            activa.SetActive(true);
    }

    IEnumerator FadeOutParaCambioDeEscena()
    {
        yield return FadeVisual(0f, 1f);
        MostrarSoloLucy(null);
        dialogo.Ocultar();
    }

    IEnumerator FadeIn()
    {
        yield return FadeVisual(1f, 0f);
    }

    IEnumerator FadeVisual(float from, float to)
    {
        pantallaNegra.gameObject.SetActive(true);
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
        if (to == 0f) pantallaNegra.gameObject.SetActive(false);
    }

    IEnumerator EsperarDialogo()
    {
        bool terminado = false;
        System.Action callback = () => terminado = true;
        dialogo.OnDialogoTerminado += callback;
        yield return new WaitUntil(() => terminado);
        dialogo.OnDialogoTerminado -= callback;
    }
    IEnumerator EscribirHistoria(string historia)
    {
        textoHistoria.text = "";

        bool saltar = false;

        // Reproduce el audio completo en loop al empezar
        if (audioHistoria != null && audioCompletoMaquina != null)
        {
            audioHistoria.clip = audioCompletoMaquina;
            audioHistoria.loop = true;
            audioHistoria.Play();
        }

        // Listener para detectar clic y saltar la escritura
        StartCoroutine(EscucharClic(() => saltar = true));

        for (int i = 0; i < historia.Length; i++)
        {
            if (saltar)
            {
                textoHistoria.text = historia;
                break;
            }

            textoHistoria.text += historia[i];
            yield return new WaitForSeconds(0.03f);
        }

        // Para el audio al terminar o al saltar
        if (audioHistoria != null)
        {
            audioHistoria.Stop();
            audioHistoria.loop = false;
        }

        // Esperar clic limpio para continuar
        while (Input.GetMouseButton(0))
            yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
    }



    // 🎧 Escucha de clic en segundo plano para que sea más fluido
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


    bool historiaMostrada = false;

    IEnumerator FinalizarConHistoria(string historia)
    {
        if (historiaMostrada) yield break;
        historiaMostrada = true;

        yield return FadeOutParaCambioDeEscena();

        FondoBosque.SetActive(false);
        FondoCabaña.SetActive(false);
        FondoPrincipal.SetActive(false);
        FondoTabla.SetActive(true);

        yield return FadeIn();

        yield return StartCoroutine(EscribirHistoria(historia));

        yield return FadeVisual(0f, 1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Día 3");
    }


}