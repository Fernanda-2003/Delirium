using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text nombrePersonaje;
    public TMP_Text textoDialogo;
    public GameObject panelDialogo;     // debe tener un Image + CanvasRenderer

    [Header("Typewriter Settings")]
    public float velocidad = 0.03f;
    public AudioSource audioSource;
    public AudioClip sonidoEscritura;

    public event Action OnTextoTerminado;   // dispara cuando termina de escribir
    public event Action OnDialogoTerminado; // dispara cuando se pulsa para avanzar

    bool escribiendo;
    public bool escribiendoTexto => escribiendo;
    Coroutine escrituraActual;
    string textoCompleto = "";

    void Awake()
    {
        panelDialogo.SetActive(false);
    }

    public void MostrarDialogo(string nombre, string texto)
    {
        nombrePersonaje.text = nombre;
        textoCompleto = texto;

        if (escrituraActual != null)
            StopCoroutine(escrituraActual);

        if (audioSource != null && sonidoEscritura != null)
        {
            audioSource.clip = sonidoEscritura;
            audioSource.loop = true;
            audioSource.Play();
        }

        panelDialogo.SetActive(true);
        escribiendo = true;
        escrituraActual = StartCoroutine(EscribirTexto());
    }

    IEnumerator EscribirTexto()
    {
        textoDialogo.text = "";

        foreach (char letra in textoCompleto)
        {
            if (!escribiendo)
            {
                textoDialogo.text = textoCompleto;
                break;
            }
            textoDialogo.text += letra;
            yield return new WaitForSeconds(velocidad);
        }

        escribiendo = false;
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        OnTextoTerminado?.Invoke();

        yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0) && !IsPointerOverUIButton());

        OnDialogoTerminado?.Invoke();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && escribiendo && !IsPointerOverUIButton())
            escribiendo = false;
    }

    // Función para detectar si el clic está sobre un botón UI
    bool IsPointerOverUIButton()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult r in results)
        {
            if (r.gameObject.GetComponent<Button>() != null)
                return true; // clic sobre botón UI
        }

        return false; // clic no sobre botón UI
    }

    public void Ocultar()
    {
        panelDialogo.SetActive(false);
    }
}
