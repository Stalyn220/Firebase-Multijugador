
using UnityEngine;
using UnityEngine.InputSystem;

public class movimiento : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public float suavizadoAnimacion = 10f;

    private Animator animator;
    private Rigidbody rb;

    private float inputXActual = 0f;
    private float inputYActual = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector2 entradaTeclado = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
                entradaTeclado.y += 1;

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
                entradaTeclado.y -= 1;

            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                entradaTeclado.x -= 1;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                entradaTeclado.x += 1;
        }

        // Normalizar para evitar mayor velocidad en diagonal
        entradaTeclado = entradaTeclado.normalized;

        Vector3 direccionMovimiento = new Vector3(
            entradaTeclado.x,
            0f,
            entradaTeclado.y
        );

        // Movimiento del personaje
        if (direccionMovimiento != Vector3.zero)
        {
            transform.Translate(
                direccionMovimiento * velocidadMovimiento * Time.deltaTime,
                Space.World
            );
        }

        // Actualizar parámetros de animación
        if (animator != null)
        {
            inputXActual = Mathf.Lerp(
                inputXActual,
                entradaTeclado.x,
                Time.deltaTime * suavizadoAnimacion
            );

            inputYActual = Mathf.Lerp(
                inputYActual,
                entradaTeclado.y,
                Time.deltaTime * suavizadoAnimacion
            );

            animator.SetFloat("xVal", inputXActual);
            animator.SetFloat("yVal", inputYActual);
        }
    }
}
