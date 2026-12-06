using UnityEngine;
using UnityEngine.SceneManagement;

public class NuevoJuego : MonoBehaviour
{
    public void IniciarNuevoJuego()
    {
        // Reinicia el estado del juego si existe
        if (GameState.Instance != null)
        {
            GameState.Instance.ReiniciarEstado();
        }

        // Carga la escena de introducción
        SceneManager.LoadScene("Intro");
    }
}