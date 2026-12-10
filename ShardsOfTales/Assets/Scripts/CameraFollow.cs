using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 8f, -8f);
    public float smoothSpeed = 5f;
    public float velocidadPuntoFijo = 2.5f;   // lo rápido que viaja la cámara hacia un punto fijo

    [Header("Límites del escenario (la cámara no enseña lo de fuera)")]
    public bool usarLimites;
    public Vector2 limiteMin = new Vector2(-50f, -50f);   // esquina de abajo a la izquierda del escenario
    public Vector2 limiteMax = new Vector2(50f, 50f);     // esquina de arriba a la derecha del escenario

    private Transform puntoFijo;

    public bool EnPuntoFijo { get { return puntoFijo != null; } }

    // La cámara deja de seguir al jugador y se queda en este punto
    public void FijarEn(Transform punto)
    {
        puntoFijo = punto;
    }

    // La cámara vuelve a seguir al jugador. Si se indica un punto, solo se suelta si
    // sigue fija en ese punto (así dos zonas distintas no se pisan).
    public void Liberar(Transform punto = null)
    {
        if (punto == null || puntoFijo == punto) puntoFijo = null;
    }

    void LateUpdate()
    {
        if (puntoFijo != null)
        {
            float k = 1f - Mathf.Exp(-velocidadPuntoFijo * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, puntoFijo.position, k);
            return;
        }

        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 pos = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        if (usarLimites) pos = Limitar(pos);
        transform.position = pos;
    }

    // Dónde estaría la cámara si el jugador estuviera en esta posición (con los límites aplicados)
    public Vector3 PosicionPara(Vector3 posJugador)
    {
        Vector3 pos = posJugador + offset;
        return usarLimites ? Limitar(pos) : pos;
    }

    // Evita que el borde de la pantalla salga del escenario
    Vector3 Limitar(Vector3 pos)
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null) return pos;

        // Lo que se ve a la distancia del jugador (el plano z = 0)
        float mitadAlto = cam.orthographic
            ? cam.orthographicSize
            : Mathf.Abs(pos.z) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float mitadAncho = mitadAlto * cam.aspect;

        pos.x = Ajustar(pos.x, limiteMin.x + mitadAncho, limiteMax.x - mitadAncho);
        pos.y = Ajustar(pos.y, limiteMin.y + mitadAlto, limiteMax.y - mitadAlto);
        return pos;
    }

    // Si el escenario es más pequeño que la pantalla, la cámara se queda en el centro
    static float Ajustar(float valor, float min, float max)
    {
        if (min > max) return (min + max) * 0.5f;
        return Mathf.Clamp(valor, min, max);
    }

    // Al seleccionar la cámara, se dibuja en la Scene el rectángulo de los límites
    void OnDrawGizmosSelected()
    {
        if (!usarLimites) return;

        Gizmos.color = Color.cyan;
        Vector3 centro = new Vector3((limiteMin.x + limiteMax.x) * 0.5f, (limiteMin.y + limiteMax.y) * 0.5f, 0f);
        Vector3 tamano = new Vector3(limiteMax.x - limiteMin.x, limiteMax.y - limiteMin.y, 0.1f);
        Gizmos.DrawWireCube(centro, tamano);
    }
}