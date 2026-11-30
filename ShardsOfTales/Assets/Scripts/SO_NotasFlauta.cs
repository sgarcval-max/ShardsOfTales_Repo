using UnityEngine;

[CreateAssetMenu(fileName = "NotasFlauta", menuName = "Shards of Tales/Notas de la flauta")]
public class SO_NotasFlauta : ScriptableObject
{
    public AudioClip notaDo;
    public AudioClip notaRe;
    public AudioClip notaMi;
    public AudioClip notaFa;
    public AudioClip notaSol;
    public AudioClip notaLa;
    public AudioClip notaSi;

    [Range(0f, 1f)] public float volumen = 1f;

    [Tooltip("Si está marcada, al pulsar una nota nueva las que sigan pulsadas se desvanecen solas. Desmárcala para poder mantener varias a la vez.")]
    public bool unaNotaALaVez = true;

    [Header("Al mantener la tecla")]
    [Tooltip("Segundos que tarda la nota en llegar a su volumen al pulsar.")]
    public float duracionAtaque = 0.05f;

    [Tooltip("Segundos que tarda la nota en apagarse al soltar la tecla.")]
    public float duracionFade = 2f;

    public AudioClip Obtener(int indice)
    {
        switch (indice)
        {
            case 0: return notaDo;
            case 1: return notaRe;
            case 2: return notaMi;
            case 3: return notaFa;
            case 4: return notaSol;
            case 5: return notaLa;
            case 6: return notaSi;
            default: return null;
        }
    }
}