using UnityEngine;

// Coloca al jugador según la puerta por la que se ha llegado a la escena.
// Usa el dato que guardan las puertas (Spawn Destino). Se llama spawnCastillo
// por historia, pero sirve para todas las escenas.
public class LlegadaPorPuerta : MonoBehaviour
{
    public Transform player;

    // Un punto por cada puerta. El 0 es el inicio normal de la escena y no se toca.
    public float[] posicionesX = { -17f, 16f };
    public bool[] miraALaIzquierda = { false, true };

    public float alturaJugador = 1f;
    public Vector3 offsetCamara = new Vector3(0f, 3f, -12f);

    void Awake()
    {
        int indice = GameState.spawnCastillo;
        GameState.spawnCastillo = 0;

        if (indice <= 0 || indice >= posicionesX.Length) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.position = new Vector3(posicionesX[indice], alturaJugador, player.position.z);
        if (cc != null) cc.enabled = true;

        PlayerPlatformer2D pp = player.GetComponent<PlayerPlatformer2D>();
        if (pp != null && pp.sprite != null && indice < miraALaIzquierda.Length)
            pp.sprite.flipX = miraALaIzquierda[indice];

        Camera cam = Camera.main;
        if (cam != null) cam.transform.position = player.position + offsetCamara;
    }
}