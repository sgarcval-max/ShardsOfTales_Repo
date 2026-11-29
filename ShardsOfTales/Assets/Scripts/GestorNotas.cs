using UnityEngine;

public class GestorNotas : MonoBehaviour
{
    const int Total = 7;

    static GestorNotas instancia;

    // Se llama cada fotograma, para cada nota, diciendo si su tecla está pulsada
    public static void Actualizar(int indice, bool mantenida)
    {
        if (instancia == null)
        {
            GameObject go = new GameObject("GestorNotas");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<GestorNotas>();
        }

        instancia.Procesar(indice, mantenida);
    }

    public static void SoltarTodas()
    {
        if (instancia != null) instancia.SoltarTodasInterno();
    }

    private SO_NotasFlauta datos;
    private AudioSource[] fuentes = new AudioSource[Total];
    private bool[] tocando = new bool[Total];
    private bool[] exigeSoltar = new bool[Total];
    private float[] nivel = new float[Total];
    private int ultimoFrame;

    void Awake()
    {
        datos = Resources.Load<SO_NotasFlauta>("NotasFlauta");

        for (int i = 0; i < Total; i++)
        {
            fuentes[i] = gameObject.AddComponent<AudioSource>();
            fuentes[i].playOnAwake = false;
            fuentes[i].loop = true;
            fuentes[i].spatialBlend = 0f;
            fuentes[i].volume = 0f;
        }
    }

    void Procesar(int i, bool mantenida)
    {
        ultimoFrame = Time.frameCount;

        if (datos == null || i < 0 || i >= Total) return;

        if (mantenida)
        {
            if (!tocando[i] && !exigeSoltar[i]) Empezar(i);
        }
        else
        {
            exigeSoltar[i] = false;
            tocando[i] = false;
        }
    }

    void Empezar(int i)
    {
        AudioClip clip = datos.Obtener(i);
        if (clip == null) return;

        // Una nota nueva hace que las que sigan pulsadas se desvanezcan
        if (datos.unaNotaALaVez)
        {
            for (int j = 0; j < Total; j++)
            {
                if (j != i && tocando[j])
                {
                    tocando[j] = false;
                    exigeSoltar[j] = true;
                }
            }
        }

        tocando[i] = true;

        AudioSource f = fuentes[i];
        if (!f.isPlaying)
        {
            f.clip = clip;
            f.time = 0f;
            f.volume = 0f;
            nivel[i] = 0f;
            f.Play();
        }
    }

    void SoltarTodasInterno()
    {
        for (int i = 0; i < Total; i++)
        {
            tocando[i] = false;
            exigeSoltar[i] = false;
        }
    }

    void Update()
    {
        // Si nadie nos ha avisado en unos fotogramas (cambio de escena, por ejemplo), soltamos todo
        if (Time.frameCount - ultimoFrame > 2) SoltarTodasInterno();

        float dt = Time.unscaledDeltaTime;
        float ataque = datos != null ? Mathf.Max(0.01f, datos.duracionAtaque) : 0.05f;
        float fade = datos != null ? Mathf.Max(0.05f, datos.duracionFade) : 2f;
        float volBase = datos != null ? datos.volumen : 1f;
        float sfx = GestorAudio.VolumenSFX;

        for (int i = 0; i < Total; i++)
        {
            AudioSource f = fuentes[i];
            if (!f.isPlaying) continue;

            float objetivo = tocando[i] ? 1f : 0f;
            float paso = objetivo > nivel[i] ? dt / ataque : dt / fade;
            nivel[i] = Mathf.MoveTowards(nivel[i], objetivo, paso);

            f.volume = volBase * sfx * nivel[i] * nivel[i];

            if (!tocando[i] && nivel[i] <= 0f) f.Stop();
        }
    }
}
