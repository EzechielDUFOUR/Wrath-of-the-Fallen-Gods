using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class BossBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private Collider col;
    private BossHealth bossHealth;

    private RigidbodyConstraints constraintsBeforeStun;
    [SerializeField] private bool isStunned = false;
    public BossData bossData;

    [SerializeField] private Animator _animator;

    [Header("Climb Settings")]
    [SerializeField] private LayerMask obstacle;
    [SerializeField] private float obstacleCheckHeight = 0.45f;
    [SerializeField] private float obstacleCheckDistance = 0.5f;
    [SerializeField] private float stuckRatio = 0.35f; 
    [SerializeField] private float climbSpeed = 4f;
    private float bossSpeed, attackTimer, attackCooldown, maxAttackCooldown, minAttackCooldown;
    [SerializeField] BossAttack bloodSpearAttack;
    private Coroutine slowingRoutine;
    private PlayerSetup player;
    private bool isAttacking = false;
    private bool isUsingAttack = false;
    private List<BossAttack> bossAttacks;
    private BossAttack currentAttack;

    void Awake()
    {
        player = GameManager.Instance.player;
        attackTimer = 0f;
        if(bossData != null)
        {
            minAttackCooldown = bossData.minAttackCooldown;
            maxAttackCooldown = bossData.maxAttackCooldown;
            attackCooldown = Random.Range(minAttackCooldown, maxAttackCooldown + 1);
        }
        if (bossAttacks == null) bossAttacks = new List<BossAttack>();
        
        if (bossData != null && bossData.phases != null && bossData.phases.Count > 0 && bossData.phases[0] != null && bossData.phases[0].newAttack != null)
        {
            AddAttack(bossData.phases[0].newAttack);
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.freezeRotation = true;
        bossHealth = GetComponent<BossHealth>();
        bossSpeed = bossData.moveSpeed;
    }

    void Update()
    {
        _animator.SetFloat("HorizontalSpeed", new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude);
        attackTimer += Time.deltaTime;
        if(!isAttacking && attackTimer >= attackCooldown && (player.transform.position - transform.position).sqrMagnitude <= bloodSpearAttack.range * bloodSpearAttack.range)
        {
            currentAttack = RollAttacks();
            if(currentAttack != null)
            {
                _animator.SetTrigger(currentAttack.animationTriggerName);
                isAttacking = true;
            }

            // InstantiateAttack();
        }
    }

    public void AddAttack(BossAttack attack)
    {
        if(bossAttacks == null) bossAttacks = new List<BossAttack>();
        // if (bossAttacks.Contains(attack)) return;

        bossAttacks.Add(attack);
        Debug.Log("Added attack");
    }

    public void InstantiateAttack()
    {
        if (!isUsingAttack){
            Debug.Log("InstantiateAttack");
            isUsingAttack = true;
            SetStun(true);
            StartCoroutine(currentAttack.UseAttack(this));
        }
    }

    public void ResetAttack()
    {
        Debug.Log("ResetAttack");
        SetStun(false);
        isAttacking = false;
        isUsingAttack = false;
        attackTimer = 0f;
        attackCooldown = Random.Range(minAttackCooldown, maxAttackCooldown + 1);
    }

    private BossAttack RollAttacks()
    {
        float totalWeight = GetTotalWeight();
        float pick = 0f;
        float weightIndex = 0f;
        BossAttack attack = null;


        pick = Random.Range(0f, totalWeight);
        for(int j = 0; j < bossAttacks.Count; j++)
        {
            weightIndex += bossAttacks[j].weight;
            if(weightIndex >= pick)
            {
                attack = bossAttacks[j];
                break;
            }
        }
        if(attack == null) attack = bossAttacks[bossAttacks.Count - 1];
        return attack;
    }

    private float GetTotalWeight()
    {
        float total = 0f;
        for (int i = 0; i < bossAttacks.Count; i++)
        {
            total += bossAttacks[i].weight;
        }
        return total;
    }

    void FixedUpdate()
    {
        if (isStunned || player == null || bossData == null) return;

        Vector3 direction = player.transform.position - transform.position;
        Vector3 forward = new Vector3(direction.x, 0f, direction.z).normalized;
        if (forward.sqrMagnitude < 0.001f) return;

        Vector3 velocity = forward * bossSpeed;
        
        float currentForwardSpeed = Vector3.Dot(rb.linearVelocity, forward);
        bool isStuck = currentForwardSpeed < (bossSpeed * stuckRatio);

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

    public void StartSlowing(float percentage)
    {
        if (slowingRoutine != null) StopCoroutine(slowingRoutine);
        slowingRoutine = StartCoroutine(Slowing(percentage));
    }

    IEnumerator Slowing(float percentage)
    {
        bossSpeed = bossData.moveSpeed * (1-percentage);
        yield return new WaitForSeconds(3);
        bossSpeed = bossData.moveSpeed;
    }
}
