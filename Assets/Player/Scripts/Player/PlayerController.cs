
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputMode sprintMode = InputMode.Hold;

    private PlayerMovement movement;
    private PlayerLook playerLook;

    private bool isSprint;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        playerLook = GetComponent<PlayerLook>();
    }

    private void Update()
    {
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

    public void SetSprintMode(InputMode mode)
    {
        sprintMode = mode;
        isSprint = false;
    }
}
