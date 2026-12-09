using UnityEngine;

// El jugador de la cocina, vista de lado: se mueve a izquierda y derecha
[RequireComponent(typeof(CharacterController))]
public class PlayerCocina : MonoBehaviour
{
    public float speed = 6f;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Controles.EjeHorizontal();
        controller.Move(new Vector3(h * speed * Time.deltaTime, 0f, 0f));
    }
}
