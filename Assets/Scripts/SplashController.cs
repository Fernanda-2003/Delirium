using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashController : MonoBehaviour
{
    [Tooltip("Segundos que dura el splash antes de pasar al menú")]
    public float duration = 3f;

    [Tooltip("Nombre de la escena de menú")]
    public string menuSceneName = "MenuScene";

    void Start()
    {
        StartCoroutine(WaitAndLoad());
    }

    IEnumerator WaitAndLoad()
    {
        yield return new WaitForSeconds(duration);
        SceneManager.LoadScene(menuSceneName);
    }
}
