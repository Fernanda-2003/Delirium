using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControlEscena5 : MonoBehaviour
{
    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("UI")]
    public GameObject cajaTexto;
    public GameObject panelOpciones;
    public Button[] botonesOpciones;

    [Header("Diálogo")]
    public DialogueManager2 dialogo;

    [Header("Personajes")]
    public GameObject profGeorge;
    public GameObject catherine;
    public GameObject tom;
    public GameObject lucy;
    public GameObject alec;
    public GameObject joseph;
    public GameObject leslie;
    public GameObject Sombra;

    [Header("Referencias")]
    public OpcionesLeslieDia5 opcionesLeslie;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoOpciones;
    public AudioClip sonidoSeleccion;

    private bool dialogoTerminado = false;
    private bool esperandoOpciones = false;

    void Start()
    {
        pantallaNegra.gameObject.SetActive(true);
        cajaTexto.SetActive(false);
        panelOpciones.SetActive(false);

        profGeorge.SetActive(false);
        catherine.SetActive(false);

        foreach (var boton in botonesOpciones)
            boton.gameObject.SetActive(false);

        dialogo.OnDialogoTerminado += DialogoFinalizado;

        StartCoroutine(IniciarEscena());
    }

    void DialogoFinalizado()
    {
        dialogoTerminado = true;
    }

    void MostrarOpcionesSiCorresponde()
    {
        if (!esperandoOpciones) return;
        esperandoOpciones = false;

        panelOpciones.SetActive(true);

        botonesOpciones[0].onClick.RemoveAllListeners();
        botonesOpciones[0].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionConfrontar();
        });

        botonesOpciones[1].onClick.RemoveAllListeners();
        botonesOpciones[1].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionDefenderse();
        });

        botonesOpciones[2].onClick.RemoveAllListeners();
        botonesOpciones[2].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionSonrisa();
        });

        StartCoroutine(MostrarBotonesProgresivamente());
    }

    IEnumerator MostrarBotonesProgresivamente()
    {
        foreach (var b in botonesOpciones)
        {
            b.gameObject.SetActive(true);
            audioEfectos.PlayOneShot(sonidoOpciones);
            yield return new WaitForSeconds(0.3f);
        }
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

        // Inicia escena con George
        profGeorge.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Profesor George", "Bien, ya que estamos terminando este viaje, quiero que reflexionen en silencio. Escriban lo que sienten. No hay respuestas incorrectas.");
        yield return new WaitUntil(() => dialogoTerminado);
        profGeorge.SetActive(false);

        // Catherine se burla
        catherine.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "¿Estás escribiendo sobre tus crisis existenciales o sobre lo patético que eres?");
        yield return new WaitUntil(() => dialogoTerminado);
        catherine.SetActive(false);

        // Se activa Leslie para la reacción
        leslie.SetActive(true);
        dialogoTerminado = false;
        esperandoOpciones = true; // <- Esto lo activa
        dialogo.MostrarDialogo("Leslie Fisher", "...");
        yield return new WaitUntil(() => dialogoTerminado);

        MostrarOpcionesSiCorresponde();
    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
