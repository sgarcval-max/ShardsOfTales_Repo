using UnityEngine;
using System.Collections;

// La escalera del castillo: se sube y se baja con las teclas de arriba y abajo.
// El jugador la recorre en diagonal, así puede pasar por delante y por debajo sin chocar.
public class EscaleraCastillo : MonoBehaviour
{
    public PlayerPlatformer2D player;
    public Transform pie;           // centro del jugador al pie de la escalera
    public Transform cima;          // centro del jugador al final de los escalones
    public Transform descansillo;   // dónde queda el jugador arriba

    public float velocidad = 5f;
    public float radioPie = 1.8f;   // a qué distancia del pie se puede empezar a subir

    private bool montando;

    void Update()
    {
        if (montando || player == null || !player.enabled || Time.timeScale <= 0f) return;

        float v = Controles.EjeVertical();
        Vector3 p = player.transform.position;
        bool arriba = p.y > cima.position.y - 0.4f;

        if (!arriba && v > 0.5f &&
            Mathf.Abs(p.x - pie.position.x) <= radioPie &&
            p.y < pie.position.y + 1.5f)
        {
            StartCoroutine(Recorrer(new[] { pie.position, cima.position, descansillo.position }));
        }
        else if (arriba && v < -0.5f)
        {
            StartCoroutine(Recorrer(new[] { descansillo.position, cima.position, pie.position }));
        }
    }

    IEnumerator Recorrer(Vector3[] ruta)
    {
        montando = true;
        player.enabled = false;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Transform t = player.transform;

        for (int i = 0; i < ruta.Length; i++)
        {
            float vel = i == 0 ? 9f : velocidad;
            Vector3 destino = new Vector3(ruta[i].x, ruta[i].y, t.position.z);

            while ((t.position - destino).sqrMagnitude > 0.0001f)
            {
                t.position = Vector3.MoveTowards(t.position, destino, vel * Time.deltaTime);
                yield return null;
            }
        }

        if (cc != null) cc.enabled = true;
        player.enabled = true;
        montando = false;
    }
}
