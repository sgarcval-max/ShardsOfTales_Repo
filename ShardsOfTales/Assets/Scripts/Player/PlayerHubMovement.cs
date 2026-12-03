using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerHubMovement : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Controles.EjeHorizontal();
        float v = Controles.EjeVertical();

        // Primera persona: adelante y a los lados según hacia dónde mira el jugador
        // (la cámara gira el cuerpo del jugador con el ratón)
        Vector3 direccion = Vector3.ClampMagnitude(transform.forward * v + transform.right * h, 1f);
        Vector3 move = direccion * speed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }
}