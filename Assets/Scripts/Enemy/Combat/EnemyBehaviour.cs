using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class EnemyBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private Collider col;

    public Transform player;
    public EnemyData enemyType;

    [Header("Climb")]
    [SerializeField] private LayerMask obstacle; // Ground + Environment + Interactable (+ Default si besoin)
    [SerializeField] private float obstacleCheckHeight = 0.45f;
    [SerializeField] private float obstacleCheckDistance = 0.5f;
    [SerializeField] private float stuckRatio = 0.35f;   // bloque si vitesse avant < 35% vitesse cible
    [SerializeField] private float climbSpeed = 4f;
    [SerializeField] private float climbHoldTime = 0.18f;

    [SerializeField] private float maxClimbHeight = 1.15f;
    [SerializeField] private float climbSessionReleaseDelay = 0.08f;

    private float climbTimer;
    private float climbStartY;
    private float climbReleaseTimer;
    private bool climbSessionActive;
    private int enemyLayer;

    private readonly RaycastHit[] wallHits = new RaycastHit[8];

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        climbStartY = transform.position.y;
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    void FixedUpdate()
    {
        if (player == null || enemyType == null) return;

        Vector3 toPlayer = player.position - transform.position;
        Vector3 forward = new Vector3(toPlayer.x, 0f, toPlayer.z);

        if (forward.sqrMagnitude < 0.0001f) return;
        forward.Normalize();

        Vector3 currentXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float forwardSpeed = Vector3.Dot(currentXZ, forward);

        bool stuck = forwardSpeed < enemyType.enemyVelocity * stuckRatio;
        bool blockedByWall = stuck && IsWallAhead(forward);

        if (blockedByWall)
        {
            climbReleaseTimer = 0f;

            if (!climbSessionActive)
            {
                climbSessionActive = true;
                climbStartY = rb.position.y;
            }

            float climbedHeight = rb.position.y - climbStartY;
            if (climbedHeight < maxClimbHeight) climbTimer = climbHoldTime;
            else climbTimer = Mathf.Max(0f, climbTimer - Time.fixedDeltaTime);
        }
        else
        {
            climbReleaseTimer += Time.fixedDeltaTime;
            if (climbReleaseTimer >= climbSessionReleaseDelay) climbSessionActive = false;

            climbTimer = Mathf.Max(0f, climbTimer - Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector3(
            forward.x * enemyType.enemyVelocity,
            rb.linearVelocity.y,
            forward.z * enemyType.enemyVelocity
        );

        if (climbTimer > 0f)
        {
            float y = Mathf.Max(rb.linearVelocity.y, climbSpeed);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, y, rb.linearVelocity.z);
        }

        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }

    bool IsWallAhead(Vector3 forward)
    {
        Vector3 origin = transform.position + Vector3.up * obstacleCheckHeight;
        float radius = Mathf.Max(0.15f, col.bounds.extents.x * 0.8f);

        int hitCount = Physics.SphereCastNonAlloc(
            origin,
            radius,
            forward,
            wallHits,
            obstacleCheckDistance,
            obstacle,
            QueryTriggerInteraction.Ignore
        );

        if (hitCount <= 0) return false;

        float nearestValidHit = float.PositiveInfinity;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = wallHits[i].collider;
            if (hitCollider == null) continue;
            if (IsEnemyCollider(hitCollider)) continue;

            float d = wallHits[i].distance;
            if (d < nearestValidHit) nearestValidHit = d;
        }

        return nearestValidHit < float.PositiveInfinity;
    }

    bool IsEnemyCollider(Collider hitCollider)
    {
        if (hitCollider.attachedRigidbody == rb) return true; // ignore self
        if (enemyLayer >= 0 && hitCollider.gameObject.layer == enemyLayer) return true;
        if (hitCollider.CompareTag("Enemy")) return true;

        EnemyBehaviour otherEnemy = hitCollider.GetComponentInParent<EnemyBehaviour>();
        return otherEnemy != null && otherEnemy != this;
    }
}