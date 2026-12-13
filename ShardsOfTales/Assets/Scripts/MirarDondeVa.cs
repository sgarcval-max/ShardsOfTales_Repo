using UnityEngine;

// Hace que el dibujo mire hacia donde se mueve (voltea el sprite al cambiar de dirección).
// Sirve igual si se mueve con el teclado, andando solo o dentro de una secuencia.
public class MirarDondeVa : MonoBehaviour
{
    public SpriteRenderer[] sprites;           // vacío = todos los sprites que cuelgan de este objeto
    public bool imagenMiraALaDerecha = true;   // hacia dónde mira el dibujo original, sin voltear
    public float movimientoMinimo = 0.002f;    // lo mínimo que hay que moverse en un fotograma para girar

    private float xAnterior;
    private bool preparado;

    void Awake()
    {
        Preparar();
    }

    void Preparar()
    {
        if (preparado) return;
        preparado = true;

        if (sprites == null || sprites.Length == 0)
            sprites = GetComponentsInChildren<SpriteRenderer>(true);

        xAnterior = transform.position.x;
    }

    void LateUpdate()
    {
        float x = transform.position.x;
        float dx = x - xAnterior;
        xAnterior = x;

        // Si se mueve casi nada, no cambia. Si salta muy lejos (un teletransporte), tampoco.
        if (Mathf.Abs(dx) < movimientoMinimo || Mathf.Abs(dx) > 2f) return;

        Mirar(dx > 0f);
    }

    // También se puede llamar desde otros scripts: Mirar(true) = a la derecha
    public void Mirar(bool haciaLaDerecha)
    {
        Preparar();

        bool voltear = haciaLaDerecha != imagenMiraALaDerecha;
        foreach (SpriteRenderer sr in sprites)
            if (sr != null) sr.flipX = voltear;
    }
}