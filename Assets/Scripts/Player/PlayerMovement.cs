
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector3 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetMoveInput(Vector3 input)
    {
        moveInput = input.normalized;
    }

    private void FixedUpdate()
    {
        Vector3 direction = transform.TransformDirection(moveInput);
        Vector3 velocity = direction * moveSpeed;

        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }
}
