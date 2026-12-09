using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 8f, -8f);
    public float smoothSpeed = 5f;
    public float velocidadPuntoFijo = 2.5f;   // lo rápido que viaja la cámara hacia un punto fijo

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
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}