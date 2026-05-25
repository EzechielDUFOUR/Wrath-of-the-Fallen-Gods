using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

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
    private bool isGrounded;
    private float groundYTolerance = 0.05f;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask environmentMask;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private Vector3 groundCheckHalfExtents = new Vector3(0.22f, 0.05f, 0.22f);
    [SerializeField] private float groundCheckYOffset = 0.02f;
    private LayerMask combinedMask;
    [SerializeField] private GameObject bloodPlatform; 
    [SerializeField] private float platformSnapOffset = 0.05f;
    [SerializeField] private TextMeshProUGUI name;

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
        combinedMask = groundMask | environmentMask | interactableMask;

        if (bloodPlatform != null)
        {
            SetPlatformActive(false);
        }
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
        }
    }

    public void AddAttack(BossAttack attack)
    {
        if(bossAttacks == null) bossAttacks = new List<BossAttack>();
        bossAttacks.Add(attack);
        Debug.Log("Added attack");
    }

    public void ChangeName(string bossName)
    {
        if (name != null)
        {
            name.text = bossName;
        }
    }

    // Assigne le TextMeshProUGUI provenant de la barre de vie instanciée.
    public void SetNameText(TextMeshProUGUI text)
    {
        if (text == null) return;
        name = text;
        if (bossData != null)
        {
            name.text = bossData.bossName;
        }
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
        CheckGround();

        Vector3 direction = player.transform.position - transform.position;
        Vector3 forward = new Vector3(direction.x, 0f, direction.z).normalized;
        if (forward.sqrMagnitude < 0.001f) return;

        Vector3 velocity = forward * bossSpeed;
        
        float currentForwardSpeed = Vector3.Dot(rb.linearVelocity, forward);
        bool isStuck = currentForwardSpeed < (bossSpeed * stuckRatio);

        if (isStuck && IsWallAhead(forward))
        {
            velocity.y = climbSpeed;
            
            // Si le boss grimpe sur un mur, il n'est plus sur sa plateforme de sang
            SetPlatformActive(false);
        }
        else
        {
            bool keepAtGroundY = !isGrounded && Mathf.Abs(transform.position.y) <= groundYTolerance;

            if (keepAtGroundY)
            {
                velocity.y = 0f;
                if (Mathf.Abs(transform.position.y) > 0.0001f)
                {
                    Vector3 p = transform.position;
                    p.y = 0f;
                    transform.position = p;
                }

                SetPlatformActive(true);
            }
            else
            {
                velocity.y = rb.linearVelocity.y;
                SetPlatformActive(false);
            }
        }

        rb.linearVelocity = velocity;
        transform.rotation = Quaternion.LookRotation(forward);
    }

    private void SetPlatformActive(bool state)
    {
        if (bloodPlatform != null && bloodPlatform.activeSelf != state)
        {
            bloodPlatform.SetActive(state);
        }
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
        Vector3 origin = transform.position + Vector3.up * obstacleCheckHeight;
        float radius = col.bounds.extents.x * 0.8f;
        Vector3 forward = transform.forward;
        Vector3 destination = origin + forward * obstacleCheckDistance;

        bool hit = Physics.SphereCast(origin, radius, forward, out _, obstacleCheckDistance, obstacle);
        Gizmos.color = hit ? Color.red : Color.gray;

        Gizmos.DrawWireSphere(origin, radius);
        Gizmos.DrawLine(origin, destination);
        Gizmos.DrawWireSphere(destination, radius);
    }

    public void SetStun(bool state)
    {
        if (isStunned == state) return;
        isStunned = state;

        if (isStunned)
        {
            constraintsBeforeStun = rb.constraints;

            // PRIORITÉ 1 : Si le boss utilise une attaque (capa), on gère son maintien
            if (isUsingAttack)
            {
                // Vérification instantanée du sol
                Vector3 checkOrigin = groundCheck != null ? groundCheck.position : transform.position;
                bool groundedNow = Physics.CheckBox(checkOrigin + Vector3.up * groundCheckYOffset, groundCheckHalfExtents, Quaternion.identity, combinedMask, QueryTriggerInteraction.Ignore);
                bool treatAsGrounded = isGrounded || groundedNow || Mathf.Abs(transform.position.y) <= groundYTolerance;

                // Si le boss est vraiment au sol stable
                if (treatAsGrounded && (bloodPlatform == null || !bloodPlatform.activeSelf))
                {
                    // Sur le sol : stoppe la vitesse horizontale mais laisse la gravité normale (Y)
                    Vector3 v = rb.linearVelocity;
                    rb.linearVelocity = new Vector3(0f, v.y, 0f);
                    rb.constraints = constraintsBeforeStun
                        | RigidbodyConstraints.FreezePositionX
                        | RigidbodyConstraints.FreezePositionZ;
                }
                else
                {
                    // En l'air OU sur la plateforme de sang : on bloque TOUT (X, Y, Z) pour empêcher la chute
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                    rb.constraints = constraintsBeforeStun
                        | RigidbodyConstraints.FreezePositionX
                        | RigidbodyConstraints.FreezePositionY
                        | RigidbodyConstraints.FreezePositionZ;
                }
                return; // On s'arrête ici si c'est une attaque
            }

            // PRIORITÉ 2 : Stun classique (hors attaque) sur la plateforme de sang
            if (bloodPlatform != null && bloodPlatform.activeSelf)
            {
                float topY = float.NegativeInfinity;
                var cols = bloodPlatform.GetComponentsInChildren<Collider>();
                foreach (var c in cols)
                {
                    if (c == null) continue;
                    topY = Mathf.Max(topY, c.bounds.max.y);
                }

                if (topY > float.NegativeInfinity)
                {
                    Vector3 p = transform.position;
                    p.y = topY + platformSnapOffset;
                    transform.position = p;

                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;

                    rb.constraints = constraintsBeforeStun
                        | RigidbodyConstraints.FreezePositionX
                        | RigidbodyConstraints.FreezePositionY
                        | RigidbodyConstraints.FreezePositionZ;
                    return;
                }
            }

            // Comportement par défaut (Stun normal au sol sans attaque)
            Vector3 defaultV = rb.linearVelocity;
            rb.linearVelocity = new Vector3(0f, defaultV.y, 0f);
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

    private void CheckGround()
    {
        Vector3 checkOrigin = groundCheck != null ? groundCheck.position : transform.position;
        Vector3 boxCenter = checkOrigin + Vector3.up * groundCheckYOffset;
        isGrounded = Physics.CheckBox(
            boxCenter,
            groundCheckHalfExtents,
            Quaternion.identity,
            combinedMask,
            QueryTriggerInteraction.Ignore
        );
    }
}