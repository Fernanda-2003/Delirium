using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SalirJuego : MonoBehaviour
{
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        // Esto es para que también funcione al probar en el editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

