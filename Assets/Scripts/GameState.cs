using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persiste entre escenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ----------------------------
    // RELACIONES CON PERSONAJES
    // ----------------------------
    public int relacionConLucy = 65;         // -100 a 100
    public int relacionConJoseph = 70;
    public int relacionConAlec = 55;
    public int relacionConTom = 50;
    public int relacionConCatherine = 40;

    // ----------------------------
    // ESTADO MENTAL / CORDURA
    // ----------------------------
    public int cordura = 100;               // 100 = estable, 0 = colapso total
    public int brotes = 0;
    public bool vioEntidades = false;       // Día 1 final
    public bool escuchoVoces = false;       // Día 2 en adelante

    public enum NivelCordura
    {
        Estable,
        Inestable,
        Critica
    }

    public NivelCordura ObtenerNivelCordura()
    {
        if (cordura >= 70)
            return NivelCordura.Estable;
        else if (cordura >= 30)
            return NivelCordura.Inestable;
        else
            return NivelCordura.Critica;
    }

    // ----------------------------
    // DECISIONES CLAVE
    // ----------------------------
    public bool fueHostilConLucy = false;
    public bool defendioJoseph = false;
    public bool exploroLaCabaña = false;
    public bool actuóViolentamente = false;
    public bool hizoConfesionHonesta = false;

    public bool buscóAJoseph = false;
    public bool tomóCuchilloDeAlec = false;
    public bool rompióLazoConLucy = false;
    public bool matóAAlguien = false;

    // ----------------------------
    // RUTAS Y FINALES
    // ----------------------------
    public enum RutaFinal
    {
        Ninguno,
        Final1_Luz,       // Redención / recuperación
        Final2_Sombras,   // Ambigüedad / violencia parcial
        Final3_Delirio    // Colapso total / fatalidad
    }

    public RutaFinal rutaElegida = RutaFinal.Ninguno;

    public void EvaluarFinal()
    {
        // Puedes llamar este método al comenzar el Día 7

        if (matóAAlguien && rompióLazoConLucy)
        {
            rutaElegida = RutaFinal.Final3_Delirio;
        }
        else if (matóAAlguien || actuóViolentamente)
        {
            rutaElegida = RutaFinal.Final2_Sombras;
        }
        else
        {
            rutaElegida = RutaFinal.Final1_Luz;
        }
    }
    public void ReiniciarEstado()
    {
        // Relaciones
        relacionConLucy = 65;
        relacionConJoseph = 70;
        relacionConAlec = 55;
        relacionConTom = 50;
        relacionConCatherine = 40;

        // Cordura
        cordura = 100;
        brotes = 0;
        vioEntidades = false;
        escuchoVoces = false;

        // Decisiones
        fueHostilConLucy = false;
        defendioJoseph = false;
        exploroLaCabaña = false;
        actuóViolentamente = false;
        hizoConfesionHonesta = false;

        buscóAJoseph = false;
        tomóCuchilloDeAlec = false;
        rompióLazoConLucy = false;
        matóAAlguien = false;

        // Final
        rutaElegida = RutaFinal.Ninguno;
    }
}
