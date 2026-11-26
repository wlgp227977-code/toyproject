
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    public float WalkSpeed => moveSpeed;
    public float SprintSpeed => sprintSpeed;
    public bool IsSprinting { get; private set; }
    private Rigidbody rb;
    private PlayerCrouch crouch;
    private PlayerLean lean;
    private Vector3 moveInput;
    private bool isSprint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        crouch = GetComponent<PlayerCrouch>();
        lean = GetComponent<PlayerLean>();
    }

    public void SetMoveInput(Vector3 input, bool sprint)
    {
        moveInput = input.normalized;
        isSprint = sprint;
    }

    public void StopMovement()
    {
        moveInput = Vector3.zero;
        isSprint = false;
        IsSprinting = false;
        if (rb != null && !rb.isKinematic)
        {
            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = new Vector3(0f, velocity.y, 0f);
        }
    }

    private void FixedUpdate()
    {
        Vector3 direction = transform.TransformDirection(moveInput);

        bool crouching = crouch != null && crouch.isActiveAndEnabled && crouch.IsCrouching;
        bool wantsCrouch = crouch != null && crouch.isActiveAndEnabled && crouch.WantsCrouch;
        bool leaning = lean != null && lean.isActiveAndEnabled && lean.IsLeaning;
        bool canSprint = isSprint && moveInput.z > 0f && !crouching && !wantsCrouch && !leaning;
        IsSprinting = canSprint;
        float speed = crouching ? crouch.CrouchSpeed : (canSprint ? sprintSpeed : moveSpeed);
        
        Vector3 velocity = direction * speed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;


    }
}
