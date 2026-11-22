
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool isSprint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetMoveInput(Vector3 input, bool sprint)
    {
        moveInput = input.normalized;
        isSprint = sprint;
    }

    private void FixedUpdate()
    {
        Vector3 direction = transform.TransformDirection(moveInput);

        bool canSprint = isSprint && moveInput.z > 0f;
        float speed = canSprint ? sprintSpeed : moveSpeed;

        Vector3 velocity = direction * speed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }
}
