
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    public float WalkSpeed => moveSpeed;
    public float SprintSpeed => sprintSpeed;
    public bool IsSprinting { get; private set; }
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
        IsSprinting = canSprint;
        float speed = canSprint ? sprintSpeed : moveSpeed;
        
        Vector3 velocity = direction * speed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        //Debug.Log($"전진 입력: {moveInput.z:F2} | 달리기 입력: {isSprint} | 달리기 적용: {canSprint} | 실제 수평 속도: {horizontalVelocity.magnitude:F2}");
    }
}
