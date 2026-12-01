using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerHubMovement : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -20f;
    public float rotationSpeed = 10f;

    private CharacterController controller;
    private float verticalVelocity;
    private Transform camara;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (Camera.main != null) camara = Camera.main.transform;
    }

    void Update()
    {
        float h = Controles.EjeHorizontal();
        float v = Controles.EjeVertical();

        // Las teclas son relativas a hacia dónde mira la cámara
        Vector3 adelante = Vector3.forward;
        Vector3 derecha = Vector3.right;

        if (camara != null)
        {
            adelante = camara.forward;
            adelante.y = 0f;
            if (adelante.sqrMagnitude < 0.0001f) adelante = Vector3.forward;
            adelante.Normalize();
            derecha = Vector3.Cross(Vector3.up, adelante);
        }

        Vector3 direccion = Vector3.ClampMagnitude(adelante * v + derecha * h, 1f);

        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion destino = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, destino, rotationSpeed * Time.deltaTime);
        }

        Vector3 move = direccion * speed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }
}