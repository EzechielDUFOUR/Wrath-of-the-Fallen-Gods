using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform groundCheck;
    public LayerMask groundMask;
    public LayerMask environmentMask;
    public Transform cameraTransform;

    [Header("Rotation")]
    [SerializeField] private float modelTurnSpeed = 12f;
    public Transform playerModel;

    [Header("Ground Check")]
    [SerializeField] private Vector3 groundCheckHalfExtents = new Vector3(0.22f, 0.05f, 0.22f);
    [SerializeField] private float   groundCheckYOffset = 0.02f;

    [Header("Friction / Momentum")]
    [SerializeField] private float groundFriction = 15f;   // snappy au sol
    [SerializeField] private float airFriction    = 2.5f;  // lent en air → conserve momentum + permet le turn-gain
    [SerializeField] private float slideFriction  = 1.5f;  // très lent en slide

    [Header("Slope")]
    [SerializeField] private float slopeRayDistance   = 0.5f;
    [SerializeField] private float minSlopeAngle      = 2f;
    [SerializeField] private float slideSlopeAccel    = 22f;  // ForceMode.Acceleration downslope
    [SerializeField] private float groundAdhesionLerp = 20f;  // colle à la surface

    [Header("Slide")]
    [SerializeField] private float slideLockDuration = 0.25f;

    [Header("Landing Grace")]
    [SerializeField] private float landingGraceDuration = 0.08f; // ~5 frames à 60Hz, conserve momentum à l'atterrissage

    [Header("Debug")]
    [SerializeField] private bool  isGrounded;
    [SerializeField] private bool  isSliding;
    [SerializeField] private float currentSlopeAngle;
    [SerializeField] private float currentSpeed;

    private Rigidbody       rb;
    private CapsuleCollider capsuleCollider;
    private float           originalHeight;
    private float           x, z;
    private float           slideLockTimer;
    private float           landingGraceTimer;
    private bool            wasGrounded;
    private Vector3         slopeNormal = Vector3.up;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        capsuleCollider   = GetComponent<CapsuleCollider>();
        originalHeight    = capsuleCollider.height;
    }

    // ─────────────────────────────────────────────────────────────────────────
    void Update()
    {
        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");

        // Ground check
        isGrounded = Physics.CheckBox(
            groundCheck.position + Vector3.up * groundCheckYOffset,
            groundCheckHalfExtents,
            Quaternion.identity,
            groundMask | environmentMask,
            QueryTriggerInteraction.Ignore);

        // Slope data
        slopeNormal       = GetSlopeNormal();
        currentSlopeAngle = Vector3.Angle(slopeNormal, Vector3.up);

        // Landing grace : démarre à l'atterrissage hors slide
        if (isGrounded && !wasGrounded)
            landingGraceTimer = isSliding ? 0f : landingGraceDuration;
        if (landingGraceTimer > 0f)
            landingGraceTimer -= Time.deltaTime;

        wasGrounded = isGrounded;

        if (slideLockTimer > 0f)
            slideLockTimer -= Time.deltaTime;

        // Slide input
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isSliding && isGrounded && slideLockTimer <= 0f)
            StartSlide();

        // ── Jump AVANT le stop-slide ──────────────────────────────────────────
        // Si on relâche Shift et saute dans la même frame, isSliding est encore
        // true ici → le saut parte correctement avec le momentum du slide.
        if ((isGrounded || isSliding) && Input.GetButtonDown("Jump"))
        {
            StopSlide();
            slideLockTimer = slideLockDuration;

            Vector3 vel = rb.linearVelocity;
            vel -= slopeNormal * Vector3.Dot(vel, slopeNormal);
            vel += slopeNormal * PlayerData.Instance.jumpForce;
            rb.linearVelocity = vel;
        }

        // Stop-slide après le jump : évite d'annuler isSliding avant la vérification
        if (isSliding && !Input.GetKey(KeyCode.LeftShift))
            StopSlide();

        currentSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;
    }

    // ─────────────────────────────────────────────────────────────────────────
    void FixedUpdate()
    {
        // ── wishVec NON normalisé ─────────────────────────────────────────────
        // Clé du comportement Megabonk : chaque axe ajoute directement sa composante
        // comme dans Doom. Diagonale = √2 × baseSpeed. Pas de cap.
        // En air, le Lerp lent vers cette wishVel fait que tourner la caméra
        // pivote la cible sans effacer la vélocité existante → gain de vitesse naturel.
        Vector3 forward = cameraTransform.forward; forward.y = 0f; forward.Normalize();
        Vector3 right   = cameraTransform.right;   right.y   = 0f; right.Normalize();

        Vector3 wishVel = (forward * z + right * x)              // non normalisé
                        * PlayerData.Instance.moveSpeed
                        * PlayerData.Instance.coefMoveSpeed;
        wishVel.y = 0f;

        Vector3 currentXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // ── Friction selon l'état ─────────────────────────────────────────────
        bool inGrace = landingGraceTimer > 0f;

        if (playerModel != null)
            {
            // Priorité à la vélocité réelle, fallback sur l'input si quasi immobile
            Vector3 lookDir = currentXZ.sqrMagnitude > 0.0001f ? currentXZ : wishVel;
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude > 0.0001f)
            {
            Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            playerModel.rotation = Quaternion.Slerp(
            playerModel.rotation,
            targetRot,
            modelTurnSpeed * Time.fixedDeltaTime
            );
            }
            }

        if (!inGrace)
        {
            float friction = isSliding  ? slideFriction  :
                             isGrounded ? groundFriction  : airFriction;

            // En slide on lerp vers zéro (décélération progressive)
            // Dans tous les autres cas on lerp vers wishVel
            Vector3 target = isSliding ? Vector3.zero : wishVel;

            Vector3 newXZ = Vector3.Lerp(currentXZ, target, friction * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(newXZ.x, rb.linearVelocity.y, newXZ.z);
        }
        // else : grace frames → zéro friction, momentum intact

        // ── Accélération downslope en slide ──────────────────────────────────
        if (isSliding && isGrounded && currentSlopeAngle > minSlopeAngle)
        {
            Vector3 downSlope = Vector3.ProjectOnPlane(Vector3.down, slopeNormal).normalized;
            rb.AddForce(downSlope * slideSlopeAccel, ForceMode.Acceleration);
        }

        // ── Adhérence à la pente ─────────────────────────────────────────────
        // Projette la vélocité sur le plan de la pente au lieu d'utiliser
        // AddForce(Vector3.down) : colle le joueur dans les deux sens (montée/descente)
        if (isGrounded && currentSlopeAngle > minSlopeAngle && rb.linearVelocity.y <= 0.1f)
        {
            Vector3 projected = Vector3.ProjectOnPlane(rb.linearVelocity, slopeNormal);
            rb.linearVelocity = Vector3.Lerp(
                rb.linearVelocity, projected,
                groundAdhesionLerp * Time.fixedDeltaTime);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    void StartSlide()
    {
        isSliding         = true;
        landingGraceTimer = 0f; // le slide annule la grace
    }

    void StopSlide() => isSliding = false;

    Vector3 GetSlopeNormal()
    {
        if (Physics.Raycast(groundCheck.position, Vector3.down, out RaycastHit hit,
                            slopeRayDistance, groundMask))
            return hit.normal;
        return Vector3.up;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            groundCheck.position + Vector3.up * groundCheckYOffset,
            groundCheckHalfExtents * 2f);
    }
    
}