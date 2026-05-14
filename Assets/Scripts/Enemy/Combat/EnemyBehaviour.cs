using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class EnemyBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private Collider col;
    private EnemyHealth enemyHealth;

    private RigidbodyConstraints constraintsBeforeStun;
    [SerializeField] private bool isStunned = false;
    public Transform player;
    public EnemyData enemyType;
    [SerializeField] private float voidCheckY = -20f;

    [Header("Climb Settings")]
    [SerializeField] private LayerMask obstacle;
    [SerializeField] private float obstacleCheckHeight = 0.45f;
    [SerializeField] private float obstacleCheckDistance = 0.5f;
    [SerializeField] private float stuckRatio = 0.35f; 
    [SerializeField] private float climbSpeed = 4f;
    private float enemySpeed;
    private Coroutine slowingRoutine;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.freezeRotation = true;
        enemyHealth = GetComponent<EnemyHealth>();
        enemySpeed = enemyType.enemyVelocity;
    }

    void FixedUpdate()
    {
        CheckVoid();
        if (isStunned || player == null || enemyType == null) return;

        Vector3 direction = player.position - transform.position;
        Vector3 forward = new Vector3(direction.x, 0f, direction.z).normalized;
        if (forward.sqrMagnitude < 0.001f) return;

        Vector3 velocity = forward * enemySpeed;
        
        float currentForwardSpeed = Vector3.Dot(rb.linearVelocity, forward);
        bool isStuck = currentForwardSpeed < (enemySpeed * stuckRatio);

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

    private void OnDrawGizmosSelected()
    {
        if (col == null) col = GetComponent<Collider>();

        // Calcul des points de départ et d'arrivée identiques à ton IsWallAhead
        Vector3 origin = transform.position + Vector3.up * obstacleCheckHeight;
        float radius = col.bounds.extents.x * 0.8f;
        Vector3 forward = transform.forward;
        Vector3 destination = origin + forward * obstacleCheckDistance;

        // On vérifie si un obstacle est touché pour changer la couleur
        bool hit = Physics.SphereCast(origin, radius, forward, out _, obstacleCheckDistance, obstacle);
        Gizmos.color = hit ? Color.red : Color.gray;

        // Dessine la sphère au départ
        Gizmos.DrawWireSphere(origin, radius);

        // Dessine la ligne de trajet (le centre du cylindre)
        Gizmos.DrawLine(origin, destination);

        // Dessine la sphère à la distance maximale
        Gizmos.DrawWireSphere(destination, radius);
    }

    public void SetStun(bool state)
    {
        if (isStunned == state) return;
        isStunned = state;

        if (isStunned)
        {
            constraintsBeforeStun = rb.constraints;

            Vector3 v = rb.linearVelocity;
            rb.linearVelocity = new Vector3(0f, v.y, 0f);

            rb.constraints = constraintsBeforeStun
                | RigidbodyConstraints.FreezePositionX
                | RigidbodyConstraints.FreezePositionZ;
        }
        else
        {
            rb.constraints = constraintsBeforeStun;
        }
    }

    private void CheckVoid()
    {
        if(transform.position.y <= voidCheckY) enemyHealth.TakeDamage(99999f, false);
    }

    public void StartSlowing(float percentage)
    {
        if (slowingRoutine != null) StopCoroutine(slowingRoutine);
        slowingRoutine = StartCoroutine(Slowing(percentage));
    }

    IEnumerator Slowing(float percentage)
    {
        enemySpeed = enemyType.enemyVelocity * (1-percentage);
        yield return new WaitForSeconds(3);
        enemySpeed = enemyType.enemyVelocity;
    }
}