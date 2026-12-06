using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ControlEscena2 : MonoBehaviour
{
    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;

    [Header("Fondos (single Canvas)")]
    public GameObject fondoInicio;
    public GameObject fondoBosque;
    public GameObject fondoCabana;

    [Header("Elementos UI")]
    public GameObject panelOpciones;
    public Button[] botonesOpciones;

    [Header("Diálogo")]
    public DialogueManager2 dialogo;

    [Header("Expresiones – Profesor George")]
    public GameObject georgeShouting;
    public GameObject georgeNormal;

    [Header("Expresión – Joseph")]
    public GameObject josephFeliz;

    [Header("Expresión – Tom")]
    public GameObject tomSonriente;

    [Header("Expresiones – Lucy")]
    public GameObject lucyFeliz;
    public GameObject lucySeria;
    public GameObject lucyAsustada;

    [Header("Expresión – Alec")]
    public GameObject alecNeutral;

    [Header("Sonidos")]
    public AudioSource audioOpciones;
    public AudioClip sonidoAparicionOpcion;
    public AudioClip sonidoSeleccionOpcion;

    [Header("Referencias")]
    public OpcionesLeslieDia2 opcionesLeslie;

    private bool dialogoTerminado = false;
    private bool esperandoOpciones = false;

    void Start()
    {
        pantallaNegra.gameObject.SetActive(true);
        SetAlpha(1f);

        fondoInicio.SetActive(true);
        fondoBosque.SetActive(false);
        fondoCabana.SetActive(false);

        panelOpciones.SetActive(false);
        foreach (var btn in botonesOpciones)
        {
            btn.gameObject.SetActive(false);
            btn.onClick.AddListener(SonidoSeleccion);
        }

        OcultarExpresiones();

        dialogo.OnDialogoTerminado += () => dialogoTerminado = true;

        StartCoroutine(TransicionInicial());
    }

    IEnumerator TransicionInicial()
    {
        yield return Fade(1f, 0f);
        pantallaNegra.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.3f);

        MostrarYDialogar(georgeShouting, "Profesor George", "Hoy haremos una excursión por el bosque para estudiar la flora y fauna local. ¡No olviden sus cuadernos!");
        yield return new WaitUntil(() => dialogoTerminado);
        georgeShouting.SetActive(false);

        MostrarYDialogar(josephFeliz, "Joseph Fisher", "¡Amo las caminatas por el bosque!");
        yield return new WaitUntil(() => dialogoTerminado);
        josephFeliz.SetActive(false);

        MostrarYDialogar(tomSonriente, "Tom Harris", "¡Yo también! Es divertido y mantiene el cuerpo activo.");
        yield return new WaitUntil(() => dialogoTerminado);
       

      

        // Ahora (nota que ahora va lucyFeliz con diálogo incluido)
        yield return FadeConDialogo(lucyFeliz, fondoInicio, fondoBosque, "Lucy Miller", "¡Se siente bien estar al aire libre!");
        yield return new WaitUntil(() => dialogoTerminado);
        lucyFeliz.SetActive(false);


        MostrarYDialogar(lucySeria, "Lucy Miller", "Esperen...");
        yield return new WaitUntil(() => dialogoTerminado);
        lucySeria.SetActive(false);

        MostrarYDialogar(lucyAsustada, "Lucy Miller", "¿Dónde están los demás?... ¿Y qué es eso?");
        yield return new WaitUntil(() => dialogoTerminado);
        lucyAsustada.SetActive(false);

        MostrarYDialogar(lucyFeliz, "Lucy Miller", "Miren!... Pff, se imaginan que sea parte del recorrido?");
        yield return new WaitUntil(() => dialogoTerminado);
        lucyFeliz.SetActive(false);

        MostrarYDialogar(alecNeutral, "Alec Davis", "No. Esto no estaba en el mapa. Se siente… extraño.");
        yield return new WaitUntil(() => dialogoTerminado);
        alecNeutral.SetActive(false);

        esperandoOpciones = true;
        dialogo.OnTextoTerminado += MostrarOpcionesSiCorresponde;

        MostrarYDialogar(lucyFeliz, "Lucy Miller", "¿Qué dices, Leslie? ¿Entramos?");
        yield return new WaitUntil(() => dialogoTerminado);
  
    }

    void MostrarYDialogar(GameObject personaje, string nombre, string texto)
    {
        OcultarExpresiones();
        personaje.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo(nombre, texto);
    }
    IEnumerator FadeConDialogo(GameObject personaje, GameObject fondoOut, GameObject fondoIn, string nombre, string texto)
    {
        // 1. Fade a negro
        yield return Fade(0f, 1f); // ← Pantalla se vuelve completamente negra

        // 2. En negro: ocultar fondo anterior, personaje anterior y mostrar lo nuevo
        fondoOut.SetActive(false);
        fondoIn.SetActive(true);
        OcultarExpresiones();             // Oculta a Tom y otros
        personaje?.SetActive(true);       // Activa a Lucy (o quien sea)

        // 3. Mostrar diálogo durante pantalla negra
        dialogoTerminado = false;
        dialogo.MostrarDialogo(nombre, texto);

        // 4. Fade desde negro mostrando personaje + diálogo ya activos
        yield return Fade(1f, 0f);
    }


    private void MostrarOpcionesSiCorresponde()
    {
        if (!esperandoOpciones) return;
        esperandoOpciones = false;

        botonesOpciones[0].onClick.RemoveAllListeners();
        botonesOpciones[1].onClick.RemoveAllListeners();
        botonesOpciones[2].onClick.RemoveAllListeners();

        botonesOpciones[0].onClick.AddListener(() => { SonidoSeleccion(); opcionesLeslie.OpcionEntrar(); });
        botonesOpciones[1].onClick.AddListener(() => { SonidoSeleccion(); opcionesLeslie.OpcionSolo(); });
        botonesOpciones[2].onClick.AddListener(() => { SonidoSeleccion(); opcionesLeslie.OpcionNoEntrar(); });

        panelOpciones.SetActive(true);
        StartCoroutine(ActivarBotonesConSonido());
    }

    IEnumerator ActivarBotonesConSonido()
    {
        foreach (var btn in botonesOpciones)
        {
            btn.gameObject.SetActive(true);
            audioOpciones.PlayOneShot(sonidoAparicionOpcion);
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator Fade(float from, float to)
    {
        pantallaNegra.gameObject.SetActive(true);
        Color c = pantallaNegra.color;
        float t = 0f;
        while (t < duracionFade)
        {
            float a = Mathf.Lerp(from, to, t / duracionFade);
            pantallaNegra.color = new Color(c.r, c.g, c.b, a);
            t += Time.deltaTime;
            yield return null;
        }
        pantallaNegra.color = new Color(c.r, c.g, c.b, to);
        if (to == 0f) pantallaNegra.gameObject.SetActive(false);
    }

    void SetAlpha(float a)
    {
        var c = pantallaNegra.color;
        pantallaNegra.color = new Color(c.r, c.g, c.b, a);
    }

    public void SonidoSeleccion()
    {
        audioOpciones.PlayOneShot(sonidoSeleccionOpcion);
    }

    void OcultarExpresiones()
    {
        georgeShouting.SetActive(false);
        georgeNormal.SetActive(false);
        josephFeliz.SetActive(false);
        tomSonriente.SetActive(false);
        lucyFeliz.SetActive(false);
        lucySeria.SetActive(false);
        lucyAsustada.SetActive(false);
        alecNeutral.SetActive(false);
    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= () => dialogoTerminado = true;
        dialogo.OnTextoTerminado -= MostrarOpcionesSiCorresponde;
    }
}