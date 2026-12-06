using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControlEscena4 : MonoBehaviour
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
    public GameObject georgeNormal;
    public GameObject lucySeria;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoOpciones;
    public AudioClip sonidoSeleccion;

    [Header("Referencias")]
    public OpcionesLeslieDia4 opcionesLeslie;

    private bool dialogoTerminado = false;
    private bool esperandoOpciones = false;

    void Start()
    {
        pantallaNegra.gameObject.SetActive(true);
        cajaTexto.SetActive(false);
        panelOpciones.SetActive(false);

        georgeNormal.SetActive(false);
        lucySeria.SetActive(false);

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
            opcionesLeslie.OpcionExistir();
        });

        botonesOpciones[1].onClick.RemoveAllListeners();
        botonesOpciones[1].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionPaso();
        });

        botonesOpciones[2].onClick.RemoveAllListeners();
        botonesOpciones[2].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionSilencio();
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

        georgeNormal.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Profesor George", "Esta actividad es para fortalecer el lazo entre ustedes.");
        yield return new WaitUntil(() => dialogoTerminado);
        georgeNormal.SetActive(false);

        georgeNormal.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Profesor George", "...");
        yield return new WaitUntil(() => dialogoTerminado);
        georgeNormal.SetActive(false);

        georgeNormal.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Profesor George", "Vamos, compartan algo... Un miedo, una inseguridad. No hay juicios aquí.");
        yield return new WaitUntil(() => dialogoTerminado);
        georgeNormal.SetActive(false);

        lucySeria.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "Leslie...");
        yield return new WaitUntil(() => dialogoTerminado);
        lucySeria.SetActive(false);

        lucySeria.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "Am...");
        yield return new WaitUntil(() => dialogoTerminado);
        lucySeria.SetActive(false);

        lucySeria.SetActive(true);
        dialogoTerminado = false;
        esperandoOpciones = true;
        dialogo.MostrarDialogo("Lucy Miller", "¿Quieres ir tu primero?");
        yield return new WaitUntil(() => dialogoTerminado);
        

        MostrarOpcionesSiCorresponde();
    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
