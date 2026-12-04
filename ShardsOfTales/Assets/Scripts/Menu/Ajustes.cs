using UnityEngine;
using System.Collections.Generic;

public static class Ajustes
{
    public const int VolumenPorDefecto = 8;
    public static readonly int[] OpcionesFps = { 30, 60, 120, 0 }; // 0 = sin límite

    static bool cargado;
    static int general = VolumenPorDefecto;
    static int musica = VolumenPorDefecto;
    static int sfx = VolumenPorDefecto;
    static int sensibilidad = 5;

    static bool pantallaCompleta = true;
    static bool vsync;
    static int indiceResolucion;
    static int calidad;
    static int indiceFps = 1;
    static readonly List<Vector2Int> resoluciones = new List<Vector2Int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        Cargar();
        AudioListener.volume = general / 10f;
        AplicarPantalla();
        AplicarCalidad();
        AplicarVSync();
        AplicarFps();
    }

    static void Cargar()
    {
        if (cargado) return;
        cargado = true;

        general = Mathf.Clamp(PlayerPrefs.GetInt("vol_general", VolumenPorDefecto), 0, 10);
        musica = Mathf.Clamp(PlayerPrefs.GetInt("vol_musica", VolumenPorDefecto), 0, 10);
        sfx = Mathf.Clamp(PlayerPrefs.GetInt("vol_sfx", VolumenPorDefecto), 0, 10);
        sensibilidad = Mathf.Clamp(PlayerPrefs.GetInt("sensibilidad", 5), 1, 10);

        resoluciones.Clear();
        foreach (Resolution r in Screen.resolutions)
        {
            Vector2Int v = new Vector2Int(r.width, r.height);
            if (!resoluciones.Contains(v)) resoluciones.Add(v);
        }
        if (resoluciones.Count == 0)
            resoluciones.Add(new Vector2Int(Screen.width, Screen.height));

        pantallaCompleta = PlayerPrefs.GetInt("gfx_full", 1) == 1;

        int w = PlayerPrefs.GetInt("gfx_resw", Screen.currentResolution.width);
        int h = PlayerPrefs.GetInt("gfx_resh", Screen.currentResolution.height);
        indiceResolucion = resoluciones.IndexOf(new Vector2Int(w, h));
        if (indiceResolucion < 0) indiceResolucion = resoluciones.Count - 1;

        calidad = Mathf.Clamp(PlayerPrefs.GetInt("gfx_cal", QualitySettings.GetQualityLevel()),
            0, QualitySettings.names.Length - 1);
        vsync = PlayerPrefs.GetInt("gfx_vsync", QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;
        indiceFps = Mathf.Clamp(PlayerPrefs.GetInt("gfx_fps", 1), 0, OpcionesFps.Length - 1);
    }

    // ---------- Sonido ----------

    public static int General { get { Cargar(); return general; } }
    public static int Musica { get { Cargar(); return musica; } }
    public static int SFX { get { Cargar(); return sfx; } }

    // canal: 0 = general, 1 = música, 2 = efectos
    public static int GetVolumen(int canal)
    {
        Cargar();
        if (canal == 0) return general;
        if (canal == 1) return musica;
        return sfx;
    }

    public static void SetVolumen(int canal, int valor)
    {
        Cargar();
        valor = Mathf.Clamp(valor, 0, 10);

        if (canal == 0)
        {
            general = valor;
            PlayerPrefs.SetInt("vol_general", valor);
            AudioListener.volume = valor / 10f;
        }
        else if (canal == 1)
        {
            musica = valor;
            PlayerPrefs.SetInt("vol_musica", valor);
        }
        else
        {
            sfx = valor;
            PlayerPrefs.SetInt("vol_sfx", valor);
        }

        PlayerPrefs.Save();
    }

    public static void RestaurarSonido()
    {
        for (int c = 0; c < 3; c++) SetVolumen(c, VolumenPorDefecto);
    }

    // ---------- Juego ----------

    public const int SensibilidadPorDefecto = 5;

    // De 1 a 10 (10 = 100 %)
    public static int Sensibilidad { get { Cargar(); return sensibilidad; } }

    public static void SetSensibilidad(int valor)
    {
        Cargar();
        sensibilidad = Mathf.Clamp(valor, 1, 10);
        PlayerPrefs.SetInt("sensibilidad", sensibilidad);
        PlayerPrefs.Save();
    }

    public static void RestaurarSensibilidad()
    {
        SetSensibilidad(SensibilidadPorDefecto);
    }

    // ---------- Gráficos ----------

    public static bool PantallaCompleta { get { Cargar(); return pantallaCompleta; } }
    public static bool VSync { get { Cargar(); return vsync; } }

    public static void SetPantallaCompleta(bool valor)
    {
        Cargar();
        pantallaCompleta = valor;
        PlayerPrefs.SetInt("gfx_full", valor ? 1 : 0);
        PlayerPrefs.Save();
        AplicarPantalla();
    }

    public static void CambiarResolucion(int dir)
    {
        Cargar();
        int n = resoluciones.Count;
        indiceResolucion = (indiceResolucion + dir + n) % n;
        PlayerPrefs.SetInt("gfx_resw", resoluciones[indiceResolucion].x);
        PlayerPrefs.SetInt("gfx_resh", resoluciones[indiceResolucion].y);
        PlayerPrefs.Save();
        AplicarPantalla();
    }

    public static void CambiarCalidad(int dir)
    {
        Cargar();
        int n = QualitySettings.names.Length;
        calidad = (calidad + dir + n) % n;
        PlayerPrefs.SetInt("gfx_cal", calidad);
        PlayerPrefs.Save();
        AplicarCalidad();
        AplicarVSync();
    }

    public static void SetVSync(bool valor)
    {
        Cargar();
        vsync = valor;
        PlayerPrefs.SetInt("gfx_vsync", valor ? 1 : 0);
        PlayerPrefs.Save();
        AplicarVSync();
    }

    public static void CambiarFps(int dir)
    {
        Cargar();
        int n = OpcionesFps.Length;
        indiceFps = (indiceFps + dir + n) % n;
        PlayerPrefs.SetInt("gfx_fps", indiceFps);
        PlayerPrefs.Save();
        AplicarFps();
    }

    public static void RestaurarGraficos()
    {
        Cargar();
        pantallaCompleta = true;
        indiceResolucion = resoluciones.Count - 1;
        calidad = QualitySettings.names.Length - 1;
        vsync = true;
        indiceFps = 1;

        PlayerPrefs.SetInt("gfx_full", 1);
        PlayerPrefs.SetInt("gfx_resw", resoluciones[indiceResolucion].x);
        PlayerPrefs.SetInt("gfx_resh", resoluciones[indiceResolucion].y);
        PlayerPrefs.SetInt("gfx_cal", calidad);
        PlayerPrefs.SetInt("gfx_vsync", 1);
        PlayerPrefs.SetInt("gfx_fps", indiceFps);
        PlayerPrefs.Save();

        AplicarPantalla();
        AplicarCalidad();
        AplicarVSync();
        AplicarFps();
    }

    public static string TextoResolucion()
    {
        Cargar();
        Vector2Int r = resoluciones[indiceResolucion];
        return r.x + " x " + r.y;
    }

    public static string TextoCalidad()
    {
        Cargar();
        return QualitySettings.names[calidad];
    }

    public static string TextoFps()
    {
        Cargar();
        int f = OpcionesFps[indiceFps];
        return f <= 0 ? "Sin límite" : f + " FPS";
    }

    static void AplicarPantalla()
    {
        Vector2Int r = resoluciones[indiceResolucion];
        Screen.SetResolution(r.x, r.y,
            pantallaCompleta ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
    }

    static void AplicarCalidad()
    {
        QualitySettings.SetQualityLevel(calidad, true);
    }

    static void AplicarVSync()
    {
        QualitySettings.vSyncCount = vsync ? 1 : 0;
    }

    static void AplicarFps()
    {
        int f = OpcionesFps[indiceFps];
        Application.targetFrameRate = f <= 0 ? -1 : f;
    }
}