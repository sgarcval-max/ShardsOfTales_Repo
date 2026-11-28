using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VolumenCanal : MonoBehaviour
{
    public enum Canal { Musica, SFX }

    public Canal canal = Canal.Musica;
    [Range(0f, 1f)] public float volumenBase = 1f;

    private AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
    }

    void Update()
    {
        float v = canal == Canal.Musica ? GestorAudio.VolumenMusica : GestorAudio.VolumenSFX;
        fuente.volume = volumenBase * v;
    }
}
