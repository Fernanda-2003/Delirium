using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControlEscena1 : MonoBehaviour
{
    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("Elementos UI")]
    public GameObject cajaTexto;
    public GameObject panelOpciones;
    public Button[] botonesOpciones;

    [Header("Diálogo")]
    public DialogueManager dialogo;

    [Header("Imágenes de Lucy")]
    public GameObject lucyNeutra;

    [Header("Imágenes de Leslie")]
    public GameObject leslieFastidiado;
    public GameObject leslieCalmado;

    [Header("Imágenes de Joseph")]
    public GameObject josephFeliz;

    [Header("Sonidos")]
    public AudioSource audioOpciones;
    public AudioClip sonidoAparicionOpcion;
    public AudioClip sonidoSeleccionOpcion;

    private bool dialogoTerminado = false;
    private bool esperandoOpciones = false;

    void Start()
    {
        // Validar referencias
        if (pantallaNegra == null || cajaTexto == null || panelOpciones == null || dialogo == null)
        {
            Debug.LogError("Faltan referencias en ControlEscena1.");
            return;
        }

        // Estado inicial
        pantallaNegra.gameObject.SetActive(true);
        cajaTexto.SetActive(false);
        panelOpciones.SetActive(false);
        lucyNeutra.SetActive(false);
        leslieFastidiado.SetActive(false);
        leslieCalmado.SetActive(false);
        josephFeliz.SetActive(false);

        // Prepara los botones de opción
        foreach (var boton in botonesOpciones)
        {
            boton.gameObject.SetActive(false);
            boton.onClick.AddListener(SonidoSeleccion);
        }

        // Suscribir eventos de diálogo
        dialogo.OnDialogoTerminado += DialogoFinalizado;
        dialogo.OnTextoTerminado += MostrarOpcionesSiCorresponde;

        // Inicia la secuencia
        StartCoroutine(TransicionInicial());
    }

    private void DialogoFinalizado()
    {
        dialogoTerminado = true;
    }

    private void MostrarOpcionesSiCorresponde()
    {
        if (esperandoOpciones)
        {
            esperandoOpciones = false;
            panelOpciones.SetActive(true);
            StartCoroutine(ActivarBotonesConSonido());
        }
    }

    IEnumerator ActivarBotonesConSonido()
    {
        foreach (var boton in botonesOpciones)
        {
            boton.gameObject.SetActive(true);
            audioOpciones.PlayOneShot(sonidoAparicionOpcion);
            yield return new WaitForSeconds(0.25f);
        }
    }

    IEnumerator TransicionInicial()
    {
        // 1) Fade-in desde negro
        float tiempo = 0f;
        Color colorInicial = pantallaNegra.color;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, 0f);
        pantallaNegra.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.3f);
        cajaTexto.SetActive(true);

        // 2) Leslie fastidiado
        leslieFastidiado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "Joseph está muy animado...");
        yield return new WaitUntil(() => dialogoTerminado);

        // 3) Joseph feliz
        leslieFastidiado.SetActive(false);
        josephFeliz.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Joseph Fisher", "*Hablando con los chicos que se sientan atrás de él* ¿Cómo estuvo su fin de semana, chicos?");
        yield return new WaitUntil(() => dialogoTerminado);
        josephFeliz.SetActive(false);

        // 4) Leslie calmado
        leslieCalmado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "...Oh, creo que Lucy viene hacia acá...");
        yield return new WaitUntil(() => dialogoTerminado);

        // 5) Lucy aparece
        leslieCalmado.SetActive(false);
        lucyNeutra.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Lucy Miller", "*Sentándose junto a Leslie*");
        yield return new WaitUntil(() => dialogoTerminado);

        // 6) Diálogo principal y muestra de opciones
        dialogoTerminado = false;
        esperandoOpciones = true;
        dialogo.MostrarDialogo("Lucy Miller", "¿Seguro que estás bien, Leslie? Apenas has dicho una palabra desde que salimos.");
        yield return new WaitUntil(() => dialogoTerminado);

        // ¡La transición a Escena1Parte2 la maneja OpcionesLucy luego del clic del jugador!
    }

    void MostrarSoloLucy(GameObject activa)
    {
        lucyNeutra.SetActive(false);
        if (activa != null)
            activa.SetActive(true);
    }

    public void SonidoSeleccion()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);
    }

    private void OnDestroy()
    {
        if (dialogo != null)
        {
            dialogo.OnDialogoTerminado -= DialogoFinalizado;
            dialogo.OnTextoTerminado -= MostrarOpcionesSiCorresponde;
        }
    }

}
