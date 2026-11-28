using UnityEngine;

public static class GestorAudio
{
    // El volumen GENERAL se aplica solo (AudioListener.volume). Estos son los otros dos.
    public static float VolumenMusica { get { return Ajustes.Musica / 10f; } }
    public static float VolumenSFX { get { return Ajustes.SFX / 10f; } }

    static AudioSource fuente;
    static AudioClip[] tonos = new AudioClip[3];
    static float ultimoPitido = -10f;

    // canal: 0 = general, 1 = música, 2 = efectos
    public static void PitidoPrueba(int canal)
    {
        if (Time.unscaledTime - ultimoPitido < 0.12f) return;
        ultimoPitido = Time.unscaledTime;

        Asegurar();

        if (tonos[canal] == null)
        {
            float[] frecuencias = { 440f, 330f, 660f };
            tonos[canal] = CrearTono(frecuencias[canal], 0.15f);
        }

        float vol = canal == 1 ? VolumenMusica : (canal == 2 ? VolumenSFX : 1f);
        fuente.PlayOneShot(tonos[canal], vol);
    }

    // Para cuando tengas efectos de sonido
    public static void ReproducirSFX(AudioClip clip)
    {
        if (clip == null) return;
        Asegurar();
        fuente.PlayOneShot(clip, VolumenSFX);
    }

    static void Asegurar()
    {
        if (fuente != null) return;

        GameObject go = new GameObject("GestorAudio");
        UnityEngine.Object.DontDestroyOnLoad(go);
        fuente = go.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
    }

    static AudioClip CrearTono(float frecuencia, float duracion)
    {
        int rate = 44100;
        int n = (int)(rate * duracion);
        float[] datos = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)rate;
            float envolvente = 1f - i / (float)n;
            datos[i] = Mathf.Sin(2f * Mathf.PI * frecuencia * t) * 0.4f * envolvente;
        }

        AudioClip clip = AudioClip.Create("tono", n, 1, rate, false);
        clip.SetData(datos, 0);
        return clip;
    }
}