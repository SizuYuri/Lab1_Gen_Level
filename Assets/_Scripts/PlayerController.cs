using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private float groundCheckOffset = 1.0f;

    private Rigidbody rb;
    private bool isGrounded;
    private float horizontal;
    private float vertical;
    private bool jumpRequested;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        isGrounded = Physics.CheckSphere(
            transform.position - Vector3.up * groundCheckOffset,
            groundCheckRadius,
            groundMask
        );

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        Vector3 currentVelocity = rb.velocity;
        rb.velocity = new Vector3(
            moveDirection.x * speed,
            currentVelocity.y,
            moveDirection.z * speed
        );

        if (jumpRequested)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 checkPosition = transform.position - Vector3.up * groundCheckOffset;
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }
}