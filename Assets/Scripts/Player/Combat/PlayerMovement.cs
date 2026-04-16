using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Range(0f, 89f)] private float slideBoostMinAngle = 10f;
    [SerializeField] private float mildSlopeFriction = 0.9f;
    [SerializeField, Range(0f, 89f)] private float autoSlideMinAngle = 45f;
    [SerializeField] private float walkAcceleration = 40f;
    [SerializeField] private float walkDeceleration = 60f;
    [SerializeField] private float airAcceleration = 15f;
    [SerializeField] private float slideSlopeFriction = 0.25f;
    [SerializeField] private float slideSteerLerp = 8f;
    [SerializeField] private float maxSlideSpeedMultiplier = 3.5f;
    private RaycastHit slopeHit;
    private bool hasSlopeHit;
    private float slopeAngle;
    private RigidbodyConstraints constraintsBeforeStun;

    [Header("Detection Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask environmentMask;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private Vector3 groundCheckHalfExtents = new Vector3(0.22f, 0.05f, 0.22f);
    [SerializeField] private float groundCheckYOffset = 0.02f;
    [SerializeField] private float slopeRaycastDistance = 0.8f;

    [Header("Movement Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float slideForce = 300f;
    [SerializeField] private float slideFriction = 1f;
    [SerializeField] private float stopSpeedThreshold = 0.5f;

    [Header("State (Debug)")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isJumping;
    [SerializeField] private bool isStunned;
    public bool isSliding;

    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;
    private LayerMask combinedMask;
    
    [SerializeField] private Animator _animator;
    [SerializeField] private float maxAnimationSpeed;
    [SerializeField] private Transform playerModel;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        
        // On combine les masques une seule fois pour optimiser
        combinedMask = groundMask | environmentMask | interactableMask;
        cameraTransform = Camera.main.transform;
    }

    public void SetStun(bool state)
    {
        if (isStunned == state) return;
        isStunned = state;

        if (isStunned)
        {
            isSliding = false;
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

    void Update()
    {
        if(isStunned) return;
        HandleInputs();
        CheckGround();
        HandleJump();
        HandleSlideState();

        // Rotation du playerModel selon sa direction
        Vector3 moveDirection = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            playerModel.rotation = Quaternion.Slerp(playerModel.rotation, targetRotation, Time.deltaTime * 10f);
        }
        
        // Animations //

        _animator.SetFloat("HorizontalSpeed", new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude);
        _animator.SetFloat("VerticalSpeed", rb.linearVelocity.y);

        if (new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude < maxAnimationSpeed)
        {
            _animator.SetFloat("AnimationSpeed", new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude);
        }
        else
        {
            _animator.SetFloat("maxAnimationSpeed", maxAnimationSpeed);
        }
        _animator.SetBool("Jumping", isJumping);
        _animator.SetBool("Grounded", isGrounded);
        _animator.SetBool("Sliding", isSliding);
    }

    void FixedUpdate()
    {
        if (isStunned) return;

        bool autoSlopeSlide = isGrounded && hasSlopeHit && slopeAngle >= autoSlideMinAngle;
        if (isSliding || autoSlopeSlide) SlidingMovement();
        else StandardMovement();
    }

    private void HandleInputs()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }

    private void CheckGround()
    {
        Vector3 boxCenter = groundCheck.position + Vector3.up * groundCheckYOffset;
        isGrounded = Physics.CheckBox(
            boxCenter,
            groundCheckHalfExtents,
            Quaternion.identity,
            combinedMask,
            QueryTriggerInteraction.Ignore
        );

        if (isGrounded)
        {
            LayerMask slopeMask = groundMask | environmentMask;
            hasSlopeHit = Physics.Raycast(
                groundCheck.position + Vector3.up * 0.1f,
                Vector3.down,
                out slopeHit,
                slopeRaycastDistance + 0.2f,
                slopeMask,
                QueryTriggerInteraction.Ignore
            );

            slopeAngle = hasSlopeHit ? Vector3.Angle(Vector3.up, slopeHit.normal) : 0f;
        }
        else
        {
            hasSlopeHit = false;
            slopeAngle = 0f;
            isJumping = false;
        }
    }

    private void HandleJump()
    {
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            // Application directe de la force de saut via PlayerData
            isJumping = true;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, PlayerData.Instance.jumpForce, rb.linearVelocity.z);
        }
    }

    private void HandleSlideState()
    {
        // Start slide
        if (Input.GetKey(KeyCode.LeftShift) && !isSliding && isGrounded)
        {
            isSliding = true;
        }
        
        // Stop slide
        if (isSliding && !Input.GetKey(KeyCode.LeftShift))
        {
            isSliding = false;
        }
    }


    private void StandardMovement()
    {
        Vector3 moveDir = GetCameraRelativeDirection();
        float targetSpeed = PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;

        Vector3 targetXZ = moveDir * targetSpeed;
        Vector3 currentXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float accel = isGrounded
            ? (moveDir.sqrMagnitude > 0.001f ? walkAcceleration : walkDeceleration)
            : airAcceleration;

        Vector3 newXZ = Vector3.MoveTowards(currentXZ, targetXZ, accel * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newXZ.x, rb.linearVelocity.y, newXZ.z);

        // Empêche la glisse passive sur pente "marchable" quand pas d'input
        if (isGrounded && moveDir.sqrMagnitude < 0.001f && hasSlopeHit && slopeAngle < autoSlideMinAngle)
        {
            Vector3 gravityAlongSlope = Vector3.ProjectOnPlane(Physics.gravity, slopeHit.normal);
            rb.AddForce(-gravityAlongSlope, ForceMode.Acceleration);
        }
    }

    private void SlidingMovement()
    {
        Vector3 inputDir = GetCameraRelativeDirection();

        Vector3 xz = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float speed = xz.magnitude;

        bool slopeGivesBoost = isGrounded && hasSlopeHit && slopeAngle >= slideBoostMinAngle;

        if (inputDir.sqrMagnitude > 0.001f && speed > 0.1f)
        {
            Vector3 steeredDir = Vector3.Slerp(xz.normalized, inputDir, slideSteerLerp * Time.fixedDeltaTime).normalized;
            xz = steeredDir * speed;
        }

        if (slopeGivesBoost)
        {
            Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, slopeHit.normal).normalized;
            float slope01 = Mathf.InverseLerp(slideBoostMinAngle, 80f, slopeAngle);

            float accel = slideForce
                * Mathf.Lerp(0f, 1f, slope01)
                * PlayerData.Instance.coefMoveSpeed;

            xz += downhill * accel * Time.fixedDeltaTime;

            float friction01 = Mathf.InverseLerp(slideBoostMinAngle, autoSlideMinAngle, slopeAngle);
            float friction = Mathf.Lerp(mildSlopeFriction, slideSlopeFriction, friction01);

            xz = Vector3.MoveTowards(xz, Vector3.zero, friction * Time.fixedDeltaTime);
        }
        else
        {
            xz = Vector3.MoveTowards(xz, Vector3.zero, slideFriction * Time.fixedDeltaTime);
        }

        float walkSpeed = PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
        float maxSlideSpeed = walkSpeed * maxSlideSpeedMultiplier;
        if (xz.magnitude > maxSlideSpeed)
        {
            xz = xz.normalized * maxSlideSpeed;
        }

        rb.linearVelocity = new Vector3(xz.x, rb.linearVelocity.y, xz.z);

        if (!slopeGivesBoost && xz.magnitude < stopSpeedThreshold)
        {
            isSliding = false;
        }
    }

    private Vector3 GetCameraRelativeDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        return (forward.normalized * verticalInput + right.normalized * horizontalInput).normalized;
    }

    
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Vector3 boxCenter = groundCheck.position + Vector3.up * groundCheckYOffset;
        Gizmos.DrawWireCube(boxCenter, groundCheckHalfExtents * 2f);
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * slopeRaycastDistance);
    }
}