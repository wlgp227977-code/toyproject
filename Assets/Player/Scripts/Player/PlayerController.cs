
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputMode sprintMode = InputMode.Hold;

    private PlayerMovement movement;
    private PlayerLook playerLook;

    private PlayerCrouch crouch;
    private PlayerLean lean;
    private bool isSprint;
    private bool crouchRequested;
    private bool inputEnabled = true;
    public bool IsInputEnabled => inputEnabled && isActiveAndEnabled && Time.timeScale > 0f;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        playerLook = GetComponent<PlayerLook>();
        crouch = GetComponent<PlayerCrouch>();
        lean = GetComponent<PlayerLean>();
    }

    private void Update()
    {
        if (!IsInputEnabled)
        {
            ClearInput();
            return;
        }

        if (crouch != null && crouch.isActiveAndEnabled && Input.GetKeyDown(KeyCode.C))
        {
            crouchRequested = !crouchRequested;
            crouch.SetRequested(crouchRequested);
            if (crouchRequested) isSprint = false;
        }
        float leanInput = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
        if (lean != null && lean.isActiveAndEnabled) lean.SetLeanInput(leanInput);

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 moveInput = new Vector3(horizontal, 0f, vertical);

        if(sprintMode == InputMode.Hold)
        {
            isSprint = Input.GetKey(KeyCode.LeftShift);
        }
        else if(sprintMode == InputMode.Toggle)
        {
            if(Input.GetKeyDown(KeyCode.LeftShift))
            {
                isSprint = !isSprint;
            }
        }

        movement.SetMoveInput(moveInput, isSprint);

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        playerLook.SetLookInput(mouseX, mouseY);
    }

    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;
        if (!value) ClearInput();
    }

    private void OnDisable() => ClearInput();

    private void ClearInput()
    {
        isSprint = false;
        if (movement != null) movement.StopMovement();
        if (playerLook != null) playerLook.ClearLookInput();
        if (lean != null) lean.SetLeanInput(0f);
    }

    public void SetSprintMode(InputMode mode)
    {
        sprintMode = mode;
        isSprint = false;
    }
}
