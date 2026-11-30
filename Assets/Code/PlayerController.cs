using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Velocidad al caminar (metros por segundo)")]
    public float velocidad = 5f;
    [Tooltip("Velocidad al correr con Shift (metros por segundo)")]
    public float velocidadSprint = 9f;
    public float gravedad = -20f;

    [Header("Cámara")]
    [Tooltip("Cámara hija del jugador (si se deja vacío usa la Main Camera)")]
    public Transform camara;
    [Tooltip("Sensibilidad del ratón")]
    public float sensibilidad = 0.1f;
    [Tooltip("Límite de giro arriba/abajo en grados")]
    public float limiteVertical = 85f;

    private CharacterController controller;
    private InputAction moverAction;
    private InputAction miradaAction;
    private InputAction sprintAction;

    private float rotacionVertical;
    private float velocidadVertical;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;

        // Movimiento: WASD y flechas
        moverAction = new InputAction("Mover", InputActionType.Value);
        moverAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moverAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        // Mirada: ratón
        miradaAction = new InputAction("Mirada", InputActionType.Value, "<Mouse>/delta");

        // Sprint: Shift izquierdo (mantener)
        sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
    }

    private void OnEnable()
    {
        moverAction.Enable();
        miradaAction.Enable();
        sprintAction.Enable();
    }

    private void OnDisable()
    {
        moverAction.Disable();
        miradaAction.Disable();
        sprintAction.Disable();
    }

    private void Start()
    {
        BloquearCursor(true);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) BloquearCursor(false);
        if (Mouse.current.leftButton.wasPressedThisFrame) BloquearCursor(true);

        Mirar();
        Mover();
    }

    private void Mirar()
    {
        Vector2 mirada = miradaAction.ReadValue<Vector2>() * sensibilidad;

        transform.Rotate(0f, mirada.x, 0f);

        rotacionVertical = Mathf.Clamp(rotacionVertical - mirada.y, -limiteVertical, limiteVertical);
        if (camara != null)
            camara.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
    }

    private void Mover()
    {
        Vector2 input = moverAction.ReadValue<Vector2>();

        // Solo se corre si hay movimiento y se mantiene Shift
        bool corriendo = sprintAction.IsPressed() && input.sqrMagnitude > 0.01f;
        float velocidadActual = corriendo ? velocidadSprint : velocidad;

        Vector3 movimiento = (transform.right * input.x + transform.forward * input.y) * velocidadActual;

        if (controller.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controller.Move(movimiento * Time.deltaTime);
    }

    private void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}