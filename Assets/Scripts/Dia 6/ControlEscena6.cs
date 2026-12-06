using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ControlEscena6 : MonoBehaviour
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

    [Header("Fondos")]
    public GameObject FondoPasillo;
    public GameObject FondoCuchillo;

    [Header("Personajes")]
    public GameObject AlecEnojado;
    public GameObject AlecTriste;
    public GameObject AlecPerturbado;
    public GameObject AlecNeutro;
    public GameObject CatherineSarcastica;
    public GameObject LeslieIncomodo;
    public GameObject LeslieNeutro;
    public GameObject LeslieTriste;
    public GameObject LesliePerturbado;
    public GameObject Sombra;

    [Header("Referencias")]
    public OpcionesLeslieDia6 opcionesLeslie;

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

        AlecNeutro.SetActive(false);
        AlecEnojado.SetActive(false);
        AlecTriste.SetActive(false);
        AlecPerturbado.SetActive(false);
        CatherineSarcastica.SetActive(false);
        LeslieIncomodo.SetActive(false);
        LeslieNeutro.SetActive(false);
        LeslieTriste.SetActive(false);
        LesliePerturbado.SetActive(false);
        Sombra.SetActive(false);

    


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
            opcionesLeslie.OpcionTomar();
        });

        botonesOpciones[1].onClick.RemoveAllListeners();
        botonesOpciones[1].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionTranquilizar();
        });

        botonesOpciones[2].onClick.RemoveAllListeners();
        botonesOpciones[2].onClick.AddListener(() => {
            audioEfectos.PlayOneShot(sonidoSeleccion);
            opcionesLeslie.OpcionIrse();
        });

        StartCoroutine(MostrarBotonesProgresivamente());
    }

    IEnumerator MostrarBotonesProgresivamente()
    {
        foreach (var b in botonesOpciones)
        {
            b.gameObject.SetActive(false); // Asegurarse de que parte desactivado
        }

        yield return new WaitForSeconds(0.2f); // Pequeño delay antes de empezar

        foreach (var b in botonesOpciones)
        {
            b.gameObject.SetActive(true);
            audioEfectos.PlayOneShot(sonidoOpciones);
            yield return new WaitForSecondsRealtime(0.4f); // Usa WaitForSecondsRealtime si usas timeScale 0 en pausa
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

        // Leslie y Alec aparecen caminando
        
        AlecTriste.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Davis", "Últimamente… siento que todo lo que digo suena como una excusa. Como si ni yo mismo me creyera.");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecTriste.SetActive(false);

        AlecNeutro.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Davis", "Pero cuando estoy contigo, al menos no tengo que fingir.");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecNeutro.SetActive(false);

        LeslieNeutro.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "No tienes que fingir con nadie, Alec...");
        yield return new WaitUntil(() => dialogoTerminado);
        LeslieNeutro.SetActive(false);

        // Catherine aparece
        CatherineSarcastica.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "Vaya, vaya... El par de inadaptados paseando como si no espantaran a medio campamento.");
        yield return new WaitUntil(() => dialogoTerminado);
        CatherineSarcastica.SetActive(false);

        CatherineSarcastica.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "Dime, Alec... ¿Sigues hablando contigo mismo cuando crees que nadie escucha?");
        yield return new WaitUntil(() => dialogoTerminado);
        CatherineSarcastica.SetActive(false);

        AlecTriste.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Davis", "...");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecTriste.SetActive(false);

        LeslieIncomodo.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "Ya basta, Catherine.");
        yield return new WaitUntil(() => dialogoTerminado);
        LeslieIncomodo.SetActive(false);

        CatherineSarcastica.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", "¿O qué? ¿Vas a llorar tú también?");
        yield return new WaitUntil(() => dialogoTerminado);
        CatherineSarcastica.SetActive(false);

        CatherineSarcastica.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Catherine Díaz", " Jajaja eso pense, hasta luego par de raritos.");
        yield return new WaitUntil(() => dialogoTerminado);
        CatherineSarcastica.SetActive(false);

        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "...");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecPerturbado.SetActive(false);

        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "*Saco un cuchillo*");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecPerturbado.SetActive(false);

        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "Quiero matar a esa bastarda.");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecPerturbado.SetActive(false);

        LeslieIncomodo.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "...");
        yield return new WaitUntil(() => dialogoTerminado);
        LeslieIncomodo.SetActive(false);

        AlecTriste.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "Pero no puedo. Algo me detiene cuando lo intento. Siempre me detengo...");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecTriste.SetActive(false);

        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "...");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecPerturbado.SetActive(false);

        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Alec Lowell", "Tú… tú sí podrías, ¿No?");
        yield return new WaitUntil(() => dialogoTerminado);
        AlecPerturbado.SetActive(false);

        LeslieIncomodo.SetActive(true);
        dialogoTerminado = false;
        dialogo.MostrarDialogo("Leslie Fisher", "¿Qué?");
        yield return new WaitUntil(() => dialogoTerminado);

        pantallaNegra.gameObject.SetActive(true);

        // FadeOut
        tiempo = 0f;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }

        // Cuando la pantalla está completamente negra, ocultamos lo anterior
        LeslieIncomodo.SetActive(false);
        cajaTexto.SetActive(false);


        // Cambiar fondo
        FondoPasillo.SetActive(false);
        FondoCuchillo.SetActive(true);

        // FadeIn
        tiempo = 0f;
        while (tiempo < duracionFade)
        {
            float alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            pantallaNegra.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            tiempo += Time.deltaTime;
            yield return null;
        }

        pantallaNegra.gameObject.SetActive(false);

        // Continúa con el diálogo final + opciones
        AlecPerturbado.SetActive(true);
        dialogoTerminado = false;
        esperandoOpciones = true;
        dialogo.MostrarDialogo("Alec Davis", "Yo no puedo hacerlo… pero tú sí jeje.");
        yield return new WaitUntil(() => dialogoTerminado);

        panelOpciones.SetActive(true);
        StartCoroutine(opcionesLeslie.MostrarBotonesProgresivamente());

    }

    private void OnDestroy()
    {
        dialogo.OnDialogoTerminado -= DialogoFinalizado;
    }
}
