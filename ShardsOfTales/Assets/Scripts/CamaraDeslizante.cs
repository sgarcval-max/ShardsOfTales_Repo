using UnityEngine;

// Solo para probar el decorado: desliza la cámara a los lados con las teclas de moverse
public class CamaraDeslizante : MonoBehaviour
{
    public float velocidad = 8f;

    void Update()
    {
        float h = Controles.EjeHorizontal();
        float v = Controles.EjeVertical();

        transform.position += new Vector3(h, v, 0f) * velocidad * Time.deltaTime;
    }
}
