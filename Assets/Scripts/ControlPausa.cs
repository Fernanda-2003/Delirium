using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControlPausa : MonoBehaviour
{
    [Header("Panel de pausa")]
    public GameObject panelPausa;

    [Header("Botones dentro del panel")]
    public Button btnPausa;       // Botón para pausar el juego
    public Button btnContinuar;   // Botón para continuar el juego (dentro del panel)
    public Button btnSalir;       // Botón para salir (dentro del panel)

    private bool juegoPausado = false;
    private bool ignorarClic = false;

    private List<AudioSource> audioPausados = new List<AudioSource>();

    void Start()
    {
        panelPausa.SetActive(false);

        if (btnPausa != null)
            btnPausa.onClick.AddListener(PausarJuego);

        if (btnContinuar != null)
            btnContinuar.onClick.AddListener(ReanudarJuego);

        if (btnSalir != null)
            btnSalir.onClick.AddListener(SalirJuego);
    }

    void Update()
    {
        if (ignorarClic) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!juegoPausado)
                PausarJuego();
            else
                StartCoroutine(ReanudarConProteccionDeClic());
        }

        if (juegoPausado && Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(ReanudarConProteccionDeClic());
        }
    }

    private void PausarJuego()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
        juegoPausado = true;

        PausarAudio();
    }

    public void ReanudarJuego()
    {
        StartCoroutine(ReanudarConProteccionDeClic());
    }

    private IEnumerator ReanudarConProteccionDeClic()
    {
        ignorarClic = true;

        panelPausa.SetActive(false);
        Time.timeScale = 1f;
        juegoPausado = false;

        ReanudarAudio();

        yield return null;
        yield return new WaitForSeconds(0.1f);

        ignorarClic = false;
    }

    private void PausarAudio()
    {
        audioPausados.Clear();

        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();

        foreach (AudioSource audio in allAudioSources)
        {
            if (audio.isPlaying)
            {
                audio.Pause();
                audioPausados.Add(audio);
            }
        }
    }

    private void ReanudarAudio()
    {
        foreach (AudioSource audio in audioPausados)
        {
            if (audio != null)
                audio.UnPause();
        }
        audioPausados.Clear();
    }

    public void SalirJuego()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene"); // Cambia por el nombre de tu escena principal
    }

    private void OnDisable()
    {
        if (btnPausa != null)
            btnPausa.onClick.RemoveAllListeners();

        if (btnContinuar != null)
            btnContinuar.onClick.RemoveAllListeners();

        if (btnSalir != null)
            btnSalir.onClick.RemoveAllListeners();
    }
}
