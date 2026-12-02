using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SlimeAIMovement : MonoBehaviour
{
    [Header("Sprong & Random Beweging")]
    public float jumpForce = 6f;
    public float forwardForce = 4f;
    public float jumpCooldown = 1.2f;
    public float turnSpeed = 10f;

    [Header("Grondcheck")]
    public Transform groundCheck;
    public float groundRadius = 0.25f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private float jumpTimer;
    private bool isGrounded;
    private bool isBeingVacuumed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (isBeingVacuumed) return;

        isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundLayer);
        jumpTimer -= Time.fixedDeltaTime;

        if (isGrounded && jumpTimer <= 0f)
        {
            Vector3 randomDir = GetRandomHorizontalDirection();
            Jump(randomDir);
            jumpTimer = jumpCooldown * Random.Range(0.75f, 1.35f);
        }
    }

    private Vector3 GetRandomHorizontalDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
    }

    private void Jump(Vector3 horizontalDir)
    {
        Quaternion targetRot = Quaternion.LookRotation(horizontalDir);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));

        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        Vector3 impulse = horizontalDir * forwardForce + Vector3.up * jumpForce;
        rb.AddForce(impulse, ForceMode.Impulse);
    }

    // Roep dit aan vanuit je vacuüm-script wanneer de slime wordt opgezogen
    public void StartVacuumPull(Vector3 pullVelocity)
    {
        isBeingVacuumed = true;
        rb.useGravity = false;
        rb.linearVelocity = pullVelocity;
    }

    // Roep dit aan wanneer de slime volledig is opgezogen
    public void ConsumeSlime()
    {
        Destroy(gameObject);
    }
}