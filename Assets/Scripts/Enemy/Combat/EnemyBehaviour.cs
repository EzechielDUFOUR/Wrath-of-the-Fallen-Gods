using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class EnemyBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private Collider col;

    public Transform player;
    public EnemyData enemyType;

    [Header("Climb Settings")]
    [SerializeField] private LayerMask obstacle;
    [SerializeField] private float obstacleCheckHeight = 0.45f;
    [SerializeField] private float obstacleCheckDistance = 0.5f;
    [SerializeField] private float stuckRatio = 0.35f; 
    [SerializeField] private float climbSpeed = 4f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (player == null || enemyType == null) return;

        Vector3 direction = (player.position - transform.position);
        Vector3 forward = new Vector3(direction.x, 0f, direction.z).normalized;
        if (forward.sqrMagnitude < 0.001f) return;

        Vector3 velocity = forward * enemyType.enemyVelocity;
        
        float currentForwardSpeed = Vector3.Dot(rb.linearVelocity, forward);
        bool isStuck = currentForwardSpeed < (enemyType.enemyVelocity * stuckRatio);

        if (isStuck && IsWallAhead(forward))
        {
            velocity.y = climbSpeed; 
        }
        else
        {
            velocity.y = rb.linearVelocity.y; 
        }

        rb.linearVelocity = velocity;
        transform.rotation = Quaternion.LookRotation(forward);
    }

    bool IsWallAhead(Vector3 forward)
    {
        Vector3 origin = transform.position + Vector3.up * obstacleCheckHeight;
        float radius = col.bounds.extents.x * 0.8f;

        return Physics.SphereCast(origin, radius, forward, out _, obstacleCheckDistance, obstacle);
    }
}