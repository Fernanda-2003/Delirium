using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class DialogueManager2 : MonoBehaviour
{
    public TMP_Text nombrePersonaje;
    public TMP_Text textoDialogo;
    public GameObject panelDialogo;

    [Header("Typewriter Settings")]
    public float velocidad = 0.03f;
    public AudioSource audioSource;
    public AudioClip sonidoEscritura;

    public event Action OnTextoTerminado;
    public event Action OnDialogoTerminado;

    private bool escribiendo = false;
    private bool esperandoInput = false;
    private string textoCompleto = "";
    private Coroutine escrituraActual;

    void Awake()
    {
        panelDialogo.SetActive(false);
    }

    public void MostrarDialogo(string nombre, string texto)
    {
        nombrePersonaje.text = nombre;
        textoCompleto = texto;
        textoDialogo.text = "";

        if (escrituraActual != null)
            StopCoroutine(escrituraActual);

        escribiendo = true;
        esperandoInput = false;

        if (audioSource != null && sonidoEscritura != null)
        {
            audioSource.clip = sonidoEscritura;
            audioSource.loop = true;
            audioSource.Play();
        }

        panelDialogo.SetActive(true);
        escrituraActual = StartCoroutine(EscribirTexto());
    }

    IEnumerator EscribirTexto()
    {
        for (int i = 0; i < textoCompleto.Length; i++)
        {
            if (!escribiendo)
                break;

            textoDialogo.text += textoCompleto[i];
            yield return new WaitForSeconds(velocidad);
        }

        textoDialogo.text = textoCompleto;

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        escribiendo = false;
        esperandoInput = true;

        OnTextoTerminado?.Invoke();
    }

    void Update()
    {
        if (!panelDialogo.activeSelf)
            return;

        if (Input.GetMouseButtonDown(0) && !IsPointerOverUIButton())
        {
            if (escribiendo)
            {
                escribiendo = false;
            }
            else if (esperandoInput)
            {
                esperandoInput = false;
                OnDialogoTerminado?.Invoke();
            }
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
