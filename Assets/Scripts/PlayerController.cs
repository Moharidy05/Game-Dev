using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5.5f;
    public float stealthSpeed = 2.8f;
    public float jumpHeight = 1.4f;
    public float gravity = -18.0f;

    [Header("Mouse Orbit Camera Settings")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2.5f;
    public float cameraDistance = 4.5f;
    public float cameraHeightOffset = 1.5f;
    public float minPitch = -25f;
    public float maxPitch = 60f;

    [Header("Less Is More - Lantern & Action State")]
    public bool isStealthDimmed = false;
    [Range(0.1f, 1.0f)]
    public float stealthVisibilityMultiplier = 0.4f;

    //for hendy 34an 3l ai and for badr 34an el game logic  
    public event Action OnInteractPressed;
    public event Action OnFlarePressed;
    public event Action OnJumpExecuted;

    //for hendy
    public float VisibilityMultiplier => isStealthDimmed ? stealthVisibilityMultiplier : 1.0f;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private float yaw;
    private float pitch = 15f;
    private Transform movingPlatform;
    private Vector3 lastPlatformPosition;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        HandlePlatformCarry();
        HandleActionsInput();
        HandleMovement();
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f || cameraTransform == null) return;

        HandleCameraOrbit();
    }

    private void HandleActionsInput()
    {
        //dimming elfanous and entering stealth mode w ana masek zorar el shift
        isStealthDimmed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        //E to interact(elly le3b al3ab openworld ha yefham leh E belzat)
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnInteractPressed?.Invoke();
        }

        //f or flare (3lshan el flare yeb2a 3ndo zorar mo3ayan)
        if (Input.GetKeyDown(KeyCode.F))
        {
            OnFlarePressed?.Invoke();
        }
    }

    private void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        float currentSpeed = isStealthDimmed ? stealthSpeed : walkSpeed;
        Vector3 moveDirection = Vector3.zero;

        if (inputDir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + yaw;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 12f);

            moveDirection = (targetRotation * Vector3.forward).normalized;
        }

        // Jump input
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            OnJumpExecuted?.Invoke();
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalDisplacement = (moveDirection * currentSpeed + verticalVelocity) * Time.deltaTime;
        controller.Move(finalDisplacement);
    }

    private void HandleCameraOrbit()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivotPoint = transform.position + Vector3.up * cameraHeightOffset;
        Vector3 desiredPosition = pivotPoint - (rotation * Vector3.forward * cameraDistance);

        //3lshan el camera ma t3mlsh clipping m3 el walls aw el objects
        if (Physics.Linecast(pivotPoint, desiredPosition, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
            cameraTransform.position = hit.point + hit.normal * 0.2f;
        }
        else
        {
            cameraTransform.position = desiredPosition;
        }

        cameraTransform.LookAt(pivotPoint);
    }

    private void HandlePlatformCarry()
    {
        if (movingPlatform != null)
        {
            Vector3 platformDelta = movingPlatform.position - lastPlatformPosition;
            controller.Move(platformDelta);
            lastPlatformPosition = movingPlatform.position;
        }
    }

    public void SetMovingPlatform(Transform platform)
    {
        movingPlatform = platform;
        if (movingPlatform != null)
        {
            lastPlatformPosition = movingPlatform.position;
        }
    }

    public void TeleportTo(Vector3 targetPosition)
    {
        controller.enabled = false;
        transform.position = targetPosition;
        verticalVelocity = Vector3.zero;
        controller.enabled = true;
    }
}