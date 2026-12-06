using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControlEscena3 : MonoBehaviour
{
    public OpcionesLeslieDia3 opcionesLeslie;

    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("UI")]
    public GameObject cajaTexto;
    public GameObject panelOpciones;
    public Button[] botonesOpciones;

    [Header("Diálogo")]
    public DialogueManager3 dialogo;

    [Header("Personajes")]
    public GameObject profGeorge;
    public GameObject catherine;
    public GameObject alec;
    public GameObject leslieZumbido;
    public GameObject lucyDialogando;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip zumbido;
    public AudioClip sonidoOpciones;

    private bool dialogoTerminado = false;

    void Start()
    {
        // Oculta todo menos pantalla negra
        pantallaNegra.gameObject.SetActive(true);
        cajaTexto.SetActive(false);

        // IMPORTANTE: Mantén el panelOpciones **desactivado** al inicio
        panelOpciones.SetActive(false);

        profGeorge.SetActive(false);
        catherine.SetActive(false);
        alec.SetActive(false);
        leslieZumbido.SetActive(false);
        lucyDialogando.SetActive(false);

        // OCULTA TODOS LOS BOTONES al inicio
        foreach (var b in botonesOpciones)
            b.gameObject.SetActive(false);

        dialogo.OnDialogoTerminado += DialogoFinalizado;

        StartCoroutine(IniciarEscena());
    }

    void DialogoFinalizado()
    {
        dialogoTerminado = true;
    }

  

    IEnumerator IniciarEscena()
    {
        // Fade-in pantalla negra
        float t = 0f;
        Color colorInicial = pantallaNegra.color;
        while (t < duracionFade)
        {
            float alpha = Mathf.Lerp(1f, 0f, t / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            t += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.gameObject.SetActive(false);
        cajaTexto.SetActive(true);

        // Diálogos previos
        profGeorge.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Profesor George", "Hoy dibujarán sus emociones. No piensen, solo dejen fluir lo que sienten.");
        yield return new WaitUntil(() => dialogoTerminado);
        profGeorge.SetActive(false);

        catherine.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "¿Eso es una persona? Parece un aborto con patas.");
        yield return new WaitUntil(() => dialogoTerminado);
        catherine.SetActive(false);

        alec.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Davis", "Mierda Catherine, hasta hablas como una experta en abortos!");
        yield return new WaitUntil(() => dialogoTerminado);
        alec.SetActive(false);

        catherine.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "Es una lástima que tu madre no *Ríe a carcajadas*");
        yield return new WaitUntil(() => dialogoTerminado);
        catherine.SetActive(false);

        leslieZumbido.SetActive(true);
        audioEfectos.PlayOneShot(zumbido);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("???", "*Otra vez ese zumbido. Otra vez tú.*");
        yield return new WaitUntil(() => dialogoTerminado);
        leslieZumbido.SetActive(false);

        lucyDialogando.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "¿Leslie?...");
        yield return new WaitUntil(() => dialogoTerminado);

        opcionesLeslie.MostrarOpcionesConSonido();

    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
