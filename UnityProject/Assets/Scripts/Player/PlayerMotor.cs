using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMotor : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float mouseLookSensitivity = 2.0f;
    [SerializeField] private float touchLookSensitivity = 1.0f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float maxLookAngle = 80f;

    private const string SensitivityKey = "settings.lookSensitivity";
    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        touchLookSensitivity = PlayerPrefs.GetFloat(SensitivityKey, touchLookSensitivity);

        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;
    }

    private void Update()
    {
        Move();
        Look();
    }

    private void LateUpdate()
    {
        MobileInputState.ResetFrameLook();
    }

    public void SetTouchLookSensitivity(float value)
    {
        touchLookSensitivity = Mathf.Clamp(value, 0.2f, 3f);
    }

    private void Move()
    {
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 input = MobileInputState.Move.sqrMagnitude > 0.001f ? MobileInputState.Move : keyboard;
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 direction = transform.right * input.x + transform.forward * input.y;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Look()
    {
        if (cameraPivot == null)
            return;

        Vector2 mouseLook = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * mouseLookSensitivity;
        Vector2 look = mouseLook + MobileInputState.Look * touchLookSensitivity;
        transform.Rotate(Vector3.up * look.x);
        pitch = Mathf.Clamp(pitch - look.y, -maxLookAngle, maxLookAngle);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
