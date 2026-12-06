using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class OpcionesLucy : MonoBehaviour
{
    public DialogueManager dialogo;
    public GameObject panelOpciones;

    [Header("Imágenes en Canvas (GameObjects)")]
    public GameObject lucyFeliz;
    public GameObject lucyHerida;
    public GameObject lucyIncomoda;
    public GameObject profGeorgeShouting;   // ← Nueva referencia

    [Header("Transición visual")]
    public Image pantallaNegra;
    public float duracionFade = 2f;
    // ─────────────────────────────
    //  OPCIONES DE DIÁLOGO
    // ─────────────────────────────
    public void OpcionAmable()
    {
        GameState.Instance.fueHostilConLucy = false;

        // Relación +5   | Cordura +0
        GameState.Instance.relacionConLucy =
            Mathf.Clamp(GameState.Instance.relacionConLucy + 5, -100, 100);
        GameState.Instance.cordura =
            Mathf.Clamp(GameState.Instance.cordura /* +0 */, 0, 100);

        MostrarSoloLucy(lucyFeliz);
        panelOpciones.SetActive(false);

        dialogo.OnDialogoTerminado += OnReaccionTerminada;
        dialogo.MostrarDialogo("Lucy Miller",
            "Ah... bueno. Si necesitas hablar, aquí estoy.");
    }

    public void OpcionHostil()
    {
        GameState.Instance.fueHostilConLucy = true;

        // Relación −10  | Cordura −5
        GameState.Instance.relacionConLucy =
            Mathf.Clamp(GameState.Instance.relacionConLucy - 10, -100, 100);
        GameState.Instance.cordura =
            Mathf.Clamp(GameState.Instance.cordura - 5, 0, 100);

        MostrarSoloLucy(lucyHerida);
        panelOpciones.SetActive(false);

        dialogo.OnDialogoTerminado += OnReaccionTerminada;
        dialogo.MostrarDialogo("Lucy Miller",
            "* Lucy baja la mirada, algo herida por tus palabras *");
    }

    public void OpcionSilencio()
    {
        GameState.Instance.fueHostilConLucy = false;

        // Relación −3   | Cordura −2
        GameState.Instance.relacionConLucy =
            Mathf.Clamp(GameState.Instance.relacionConLucy - 3, -100, 100);
        GameState.Instance.cordura =
            Mathf.Clamp(GameState.Instance.cordura - 2, 0, 100);

        MostrarSoloLucy(lucyIncomoda);
        panelOpciones.SetActive(false);

        dialogo.OnDialogoTerminado += OnReaccionTerminada;
        dialogo.MostrarDialogo("Lucy Miller",
            "* Lucy guarda silencio, incómoda *");
    }

    // ─────────────────────────────
    //  CALLBACK Y TRANSICIÓN
    // ─────────────────────────────
    private void OnReaccionTerminada()
    {
        dialogo.OnDialogoTerminado -= OnReaccionTerminada;
        StartCoroutine(ProfesorYLuegoFade());
    }

    private IEnumerator ProfesorYLuegoFade()
    {
        // 0) Oculta cualquier expresión de Lucy
        MostrarSoloLucy(null);

        // 1) George aparece y habla
        profGeorgeShouting.SetActive(true);

        // Esperamos a que termine el diálogo de George completamente
        bool dialogoTerminado = false;
        void CallbackFinGeorge() => dialogoTerminado = true;

        // Suscribimos y mostramos diálogo
        dialogo.OnDialogoTerminado += CallbackFinGeorge;
        dialogo.MostrarDialogo("Profesor George",
            "Ya jóvenes, hemos llegado, bajen en orden por favor...");

        // Esperamos a que DialogueManager dispare el evento (después del clic)
        yield return new WaitUntil(() => dialogoTerminado);

        // Limpieza del evento
        dialogo.OnDialogoTerminado -= CallbackFinGeorge;




        // 2) Fade-out hacia la siguiente escena
        pantallaNegra.gameObject.SetActive(true);
        Color baseColor = pantallaNegra.color;
        float t = 0f;
        while (t < duracionFade)
        {
            float alpha = Mathf.Lerp(0f, 1f, t / duracionFade);
            pantallaNegra.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            t += Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene("Escena1Parte2");
    }
    // ─────────────────────────────
    //  UTILIDAD
    // ─────────────────────────────
    void MostrarSoloLucy(GameObject activa)
    {
        lucyFeliz.SetActive(false);
        lucyHerida.SetActive(false);
        lucyIncomoda.SetActive(false);
        GameObject.Find("Lucy Neutra")?.SetActive(false);
        if (activa != null) activa.SetActive(true);
    }
}