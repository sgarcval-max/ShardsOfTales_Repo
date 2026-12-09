using UnityEngine;

// Zona (Box Collider con Is Trigger) donde la cámara deja de seguir al jugador
// y se queda quieta en un punto. Al salir de la zona, vuelve a seguirle.
[RequireComponent(typeof(BoxCollider))]
public class ZonaCamara : MonoBehaviour
{
    public Transform puntoCamara;

    private CameraFollow camara;

    void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    CameraFollow Camara()
    {
        if (camara == null && Camera.main != null)
            camara = Camera.main.GetComponent<CameraFollow>();
        return camara;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || puntoCamara == null) return;

        CameraFollow c = Camara();
        if (c != null) c.FijarEn(puntoCamara);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        CameraFollow c = Camara();
        if (c != null) c.Liberar(puntoCamara);
    }
}
