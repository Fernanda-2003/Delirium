using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpcionesLeslieDia6 : MonoBehaviour
{
    public DialogueManager2 dialogo;
    public GameObject panelOpciones;

    [Header("Botones de opción")]
    public Button[] botonesOpciones;

    [Header("Personajes en Canvas")]
    public GameObject AlecEnojado;
    public GameObject AlecTriste;
    public GameObject AlecPerturbado;
    public GameObject CatherineSarcastica;
    public GameObject LeslieIncomodo;
    public GameObject LeslieNeutro;
    public GameObject LeslieTriste;
    public GameObject LesliePerturbado;
    public GameObject Sombra;

    [Header("Fondos")]
    public GameObject FondoPasillo;
    public GameObject FondoTabla;
    public GameObject FondoCuchillo;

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

    // ---------- OPCIONES ----------

    public void OpcionTomar()
    {
        AlecPerturbado.SetActive(false);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 15, 0, 100);
        GameState.Instance.relacionConAlec += 5;
        GameState.Instance.relacionConLucy -= 5;

        panelOpciones.SetActive(false);
        MostrarSolo(LesliePerturbado);

        System.Action fin = null;
        fin = () =>
        {
            dialogo.OnDialogoTerminado -= fin;
            StartCoroutine(Cuchillo());
        };
        dialogo.OnDialogoTerminado += fin;

        dialogo.MostrarDialogo("Leslie Fisher", "...");
    }

    public void OpcionTranquilizar()
    {
        AlecPerturbado.SetActive(false);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura + 5, 0, 100);
        GameState.Instance.relacionConAlec += 5;

        panelOpciones.SetActive(false);
        MostrarSolo(LeslieTriste);

        System.Action fin = null;
        fin = () =>
        {
            dialogo.OnDialogoTerminado -= fin;
            StartCoroutine(Calmar());
        };
        dialogo.OnDialogoTerminado += fin;

        dialogo.MostrarDialogo("Leslie Fisher", "No necesitas hacer esto. Ni tú… ni yo.");
    }

    public void OpcionIrse()
    {
        AlecPerturbado.SetActive(false);
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);

        GameState.Instance.cordura = Mathf.Clamp(GameState.Instance.cordura - 2, 0, 100);
        GameState.Instance.relacionConAlec -= 4;

        panelOpciones.SetActive(false);
        MostrarSolo(LeslieIncomodo);

        System.Action fin = null;
        fin = () =>
        {
            dialogo.OnDialogoTerminado -= fin;
            StartCoroutine(SinPalabras());
        };
        dialogo.OnDialogoTerminado += fin;

        dialogo.MostrarDialogo("Leslie Fisher", "*Me doy la vuelta y me marcho*.");
    }

    // ---------- MOSTRAR BOTONES PROGRESIVAMENTE ----------

    public IEnumerator MostrarBotonesProgresivamente()
    {
        foreach (var b in botonesOpciones)
        {
            b.gameObject.SetActive(false);
            b.interactable = false;
        }

        yield return new WaitForSeconds(0.2f);

        foreach (var b in botonesOpciones)
        {
            b.gameObject.SetActive(true);
            b.interactable = true;
            if (audioOpciones && sonidoAparicionOpcion)
                audioOpciones.PlayOneShot(sonidoAparicionOpcion);
            yield return new WaitForSeconds(0.4f);
        }
    }

    // ---------- DIÁLOGOS POR RAMA ----------
  


IEnumerator Cuchillo()
    {
        yield return FadeOutParaCambioDeEscena();

        FondoCuchillo.SetActive(false);
        FondoPasillo.SetActive(true);

        yield return FadeIn();

        MostrarSolo(AlecPerturbado);
        dialogo.MostrarDialogo("Alec Davis", "Está bien...");
        yield return EsperarDialogo();

        MostrarSolo(AlecPerturbado);
        dialogo.MostrarDialogo("Alec Davis", "Sabía que entenderías… tú también lo ves, ¿cierto?.");
        yield return EsperarDialogo();

        MostrarSolo(Sombra);
        dialogo.MostrarDialogo("????", "...Sucumbre...");
        yield return EsperarDialogo();

        MostrarSolo(LesliePerturbado);
        dialogo.MostrarDialogo("Leslie Fisher", "...");
        yield return EsperarDialogo();

        yield return FinalizarConHistoria(
            "No pude dormir. Cerré los ojos, pero las palabras de Alec seguían repitiéndose en mi cabeza. Esa mirada, esa voz quebrada... ¿De verdad pensó que yo lo haría? ¿O solo quería ver si era tan jodido como él? Y lo peor… es que por un segundo, lo consideré. Por un segundo, sentí que podía. No sé qué me asusta más: lo que él dijo, o lo que yo sentí cuando lo escuché. Me dije a mí mismo que solo trataba de calmarlo, que nunca lo haría. Pero algo dentro de mí... se agitó. Algo se rompió, o tal vez se despertó."
        );
    }

    IEnumerator Calmar()
    {
        yield return FadeOutParaCambioDeEscena();

        FondoCuchillo.SetActive(false);
        FondoPasillo.SetActive(true);

        yield return FadeIn();

        MostrarSolo(AlecTriste);
        dialogo.MostrarDialogo("Alec Davis", "Pero… no lo entiendes... ella...");
        yield return EsperarDialogo();

        MostrarSolo(LeslieTriste);
        dialogo.MostrarDialogo("Leslie Fisher", "Sí, lo entiendo. Y precisamente por eso… no vamos a dejar que nos gane así.");
        yield return EsperarDialogo();

        MostrarSolo(AlecTriste);
        dialogo.MostrarDialogo("Alec Davis", "Está bien.");
        yield return EsperarDialogo();

        MostrarSolo(AlecTriste);
        dialogo.MostrarDialogo("Alec Davis", "...");
        yield return EsperarDialogo();

        MostrarSolo(AlecTriste);
        dialogo.MostrarDialogo("Alec Davis", "Gracias Leslie...");
        yield return EsperarDialogo();

        yield return FinalizarConHistoria(
            "Me quedé en silencio mucho tiempo después de que todo terminó. No dije nada. Solo asentí, fingí que estaba bien… y me fui. Ahora estoy solo, en esta habitación donde el ruido ya no viene de afuera, sino de adentro. Lo miro todo: el techo, la pared, mis manos. Todo está en su lugar. Todo… excepto yo. Hoy no me quebré. Hoy le dije a Alec que no nos podía ganar… pero no estoy seguro de creerlo. No sé cuánto más puedo sostener esto. Aunque… tal vez, solo tal vez, no estoy tan solo en esto como pensaba. Tal vez, si él sigue aquí… yo también pueda seguir. Solo un poco más."
        );
    }

    IEnumerator SinPalabras()
    {
        yield return FadeOutParaCambioDeEscena();

        FondoCuchillo.SetActive(false);
        FondoPasillo.SetActive(true);

        yield return FadeIn();

        MostrarSolo(AlecEnojado);
        dialogo.MostrarDialogo("Alec Davis", "¿Eso es todo?.");
        yield return EsperarDialogo();

        MostrarSolo(AlecEnojado);
        dialogo.MostrarDialogo("Alec Davis", "¡Entonces estoy solo en esto!.");
        yield return EsperarDialogo();

        yield return FinalizarConHistoria(
            "No dije nada. Tal vez debería haberlo hecho. Tal vez un “Lo Siento” o un “No Puedo” habría cambiado algo… pero no. Solo me di la vuelta y me fui. A veces, el silencio es lo único que queda cuando las palabras ya no sirven. Alec se quedó ahí, gritando contra una pared que no iba a responder. Y yo… yo caminé sin mirar atrás. No porque fuera fuerte, sino porque no tenía el valor de enfrentar lo que vi en sus ojos. Esta noche me siento vacío, pero en paz. No hice lo correcto. Solo hice lo que pude."
        );
    }

    // ---------- FUNCIONES AUXILIARES ----------

    void MostrarSolo(GameObject activo)
    {
        AlecEnojado.SetActive(false);
        AlecPerturbado.SetActive(false);
        AlecTriste.SetActive(false);
        CatherineSarcastica.SetActive(false);
        LeslieNeutro.SetActive(false);
        LeslieIncomodo.SetActive(false);
        LesliePerturbado.SetActive(false);
        LeslieTriste.SetActive(false);
        Sombra.SetActive(false);

        if (activo != null)
            activo.SetActive(true);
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
        yield return FadeOutParaCambioDeEscena();

        FondoCuchillo.SetActive(false);
        FondoPasillo.SetActive(false);
        FondoTabla.SetActive(true);

        yield return FadeIn();

        yield return StartCoroutine(EscribirHistoria(historia));

        yield return FadeOut(duracionFade);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Dia 7");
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

        // Evitar clics residuales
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

    IEnumerator FadeOut(float duracion)
    {
        pantallaNegra.gameObject.SetActive(true);
        Color color = pantallaNegra.color;
        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            color.a = Mathf.Clamp01(tiempo / duracion);
            pantallaNegra.color = color;
            yield return null;
        }
    }

    IEnumerator FadeOutParaCambioDeEscena()
    {
        yield return FadeVisual(0f, 1f);
        MostrarSolo(null);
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

}
