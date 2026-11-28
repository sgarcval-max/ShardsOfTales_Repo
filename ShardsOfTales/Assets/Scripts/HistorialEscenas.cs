using UnityEngine;
using UnityEngine.SceneManagement;

public static class HistorialEscenas
{
    public static string Anterior = "";
    public static string Actual = "";

    // True si la escena anterior era un nivel (ni el hub ni la intro)
    public static bool VieneDeUnNivel
    {
        get
        {
            return !string.IsNullOrEmpty(Anterior) &&
                   Anterior != "SCN_Hub_00" &&
                   Anterior != "SCN_Intro_00";
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        Anterior = "";
        Actual = "";
        SceneManager.sceneLoaded -= AlCargar;
        SceneManager.sceneLoaded += AlCargar;
    }

    static void AlCargar(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single) return;
        Anterior = Actual;
        Actual = escena.name;
    }
}
