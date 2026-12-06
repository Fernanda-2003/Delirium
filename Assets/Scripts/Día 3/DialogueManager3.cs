using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DialogueManager3 : MonoBehaviour
{
    public TMP_Text nombrePersonaje;
    public TMP_Text textoDialogo;
    public GameObject panelDialogo;

    [Header("Escritura")]
    public float velocidad = 0.03f;
    public AudioSource audioSource;
    public AudioClip sonidoMaquinaEscribir;

    public event Action OnTextoTerminado;
    public event Action OnDialogoTerminado;

    private bool escribiendo;
    public bool escribiendoTexto => escribiendo;

    private Coroutine escrituraActual;
    private string textoCompleto = "";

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

        if (audioSource != null && sonidoMaquinaEscribir != null)
        {
            audioSource.clip = sonidoMaquinaEscribir;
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
        {
            escribiendo = false;
        }
    }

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
                return true;
        }

        return false;
    }

    public void Ocultar()
    {
        panelDialogo.SetActive(false);
    }
}
