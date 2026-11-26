
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    
    private const float MaxPitch = 85f;

    [SerializeField, Min(0f)] private float mouseSensitivity = 2f;

    private Rigidbody rb;
    [SerializeField] private Transform lookPivot;
    private Transform cameraTransform;

    private float pitch;
    private float yawInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        Camera playerCamera = GetComponentInChildren<Camera>(true);
        cameraTransform = lookPivot;

        if (cameraTransform == null && playerCamera != null &&
            playerCamera.transform != transform)
        {
            cameraTransform = playerCamera.transform;
        }

        if (cameraTransform != null)
        {
            pitch = Mathf.DeltaAngle(0f, cameraTransform.localEulerAngles.x);
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetLookInput(float mouseX, float mouseY)
    {
        float effectiveSensitivity = mouseSensitivity * GameSettings.SensitivityMultiplier;
        yawInput += mouseX * effectiveSensitivity;

        if(cameraTransform == null)
        {
            return;
        }

        pitch -= mouseY * effectiveSensitivity;
        pitch = Mathf.Clamp(pitch, -MaxPitch, MaxPitch);

        Vector3 cameraAngles = cameraTransform.localEulerAngles;
        cameraAngles.x = pitch;
        cameraTransform.localEulerAngles = cameraAngles;
    }

    public void ClearLookInput() => yawInput = 0f;

    private void FixedUpdate()
    {
        Quaternion rotation = Quaternion.Euler(0f, yawInput, 0f);

        rb.MoveRotation(rb.rotation * rotation);

        yawInput = 0f;
    }
}
