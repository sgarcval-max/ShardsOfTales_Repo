using UnityEngine;

public class PuzzleNotas : MonoBehaviour
{
    public GameObject[] plataformas;
    public int[] secuencia = { 3, 5, 1 };
    public Color colorApagado = new Color(0.25f, 0.25f, 0.25f);
    public Color colorEncendido = new Color(1f, 0.85f, 0.2f);

    private int siguiente;
    private bool jugadorDentro;

    void Start()
    {
        foreach (GameObject p in plataformas)
            Poner(p, false);
    }

    void OnEnable()
    {
        FlautaPlayer.OnNotaTocada += NotaTocada;
    }

    void OnDisable()
    {
        FlautaPlayer.OnNotaTocada -= NotaTocada;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) jugadorDentro = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) jugadorDentro = false;
    }

    void NotaTocada(int nota)
    {
        if (!jugadorDentro) return;
        if (siguiente >= plataformas.Length || siguiente >= secuencia.Length) return;

        if (nota == secuencia[siguiente])
        {
            Poner(plataformas[siguiente], true);
            siguiente++;
        }
    }

    private CharacterController jugador;

    // Las plataformas encendidas solo son sólidas si estás encima de ellas.
    // Desde abajo o desde el lado las atraviesas, así que nunca puedes quedarte atrapado.
    void Update()
    {
        if (jugador == null)
        {
            PlayerPlatformer2D p = FindFirstObjectByType<PlayerPlatformer2D>();
            if (p != null) jugador = p.GetComponent<CharacterController>();
            if (jugador == null) return;
        }

        float pies = jugador.bounds.min.y;
        int encendidas = Mathf.Min(siguiente, plataformas.Length);

        for (int i = 0; i < encendidas; i++)
        {
            Renderer r = plataformas[i].GetComponent<Renderer>();
            Collider c = plataformas[i].GetComponent<Collider>();
            if (r == null || c == null) continue;

            c.enabled = pies >= r.bounds.max.y - 0.05f;
        }
    }

    void Poner(GameObject p, bool encendida)
    {
        p.GetComponent<Renderer>().material.color = encendida ? colorEncendido : colorApagado;
        p.GetComponent<Collider>().enabled = encendida;
    }
}