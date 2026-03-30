using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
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
        isStunned = state;

        if (isStunned)
        {
            rb.linearVelocity = Vector3.zero;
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
        if(isStunned) return;
        if (isSliding) SlidingMovement();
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
        isGrounded = Physics.CheckBox(boxCenter, groundCheckHalfExtents, Quaternion.identity, combinedMask, QueryTriggerInteraction.Ignore);
        if(isGrounded == false) isJumping = false;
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

        // Calcul de la vitesse cible
        Vector3 targetVelocity = moveDir * PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
        targetVelocity.y = rb.linearVelocity.y;

        // Conservation d'élan : Si on va déjà plus vite que la vitesse cible, on garde notre vélocité actuelle dans la nouvelle direction
        float currentSpeedXZ = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).sqrMagnitude;
        float targetSpeedXZ = new Vector2(targetVelocity.x, targetVelocity.z).sqrMagnitude;

        if (currentSpeedXZ > targetSpeedXZ)
        {
            float magnitude = Mathf.Sqrt(currentSpeedXZ);
            targetVelocity.x = moveDir.x * magnitude;
            targetVelocity.z = moveDir.z * magnitude;
        }

        rb.linearVelocity = targetVelocity;


    }

    private void SlidingMovement()
    {
        Vector3 inputDir = GetCameraRelativeDirection();
        float currentSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;

        // 1. Redirection Brute (Air & Sol)
        if (inputDir.magnitude > 0.1f && currentSpeed > 1f)
        {
            Vector3 newVel = inputDir * currentSpeed;
            newVel.y = rb.linearVelocity.y;
            rb.linearVelocity = newVel;
        }

        // 2. Physique du Slide (Pente vs Plat)
        RaycastHit hit;
        bool onSlope = Physics.Raycast(groundCheck.position, Vector3.down, out hit, slopeRaycastDistance, groundMask);

        if (isGrounded)
        {
            if (onSlope)
            {
                Vector3 slopeDir = Vector3.ProjectOnPlane(cameraTransform.forward, hit.normal).normalized;
                float angle = Vector3.Angle(Vector3.up, hit.normal);
                bool isDescending = slopeDir.y < -0.05f;

                if (isDescending && angle > 5f)
                {
                    // Accélération dynamique basée sur PlayerData
                    rb.AddForce(slopeDir * slideForce * PlayerData.Instance.coefMoveSpeed * Time.fixedDeltaTime, ForceMode.Acceleration);
                }
                else
                {
                    ApplyFriction();
                }
            }
            else
            {
                ApplyFriction();
            }
        }
        // Si en l'air (!isGrounded), la vitesse est conservée naturellement (pas de friction)
    }

    private void ApplyFriction()
    {
        if (!isGrounded) return;

        Vector3 vel = rb.linearVelocity;
        vel.x = Mathf.Lerp(vel.x, 0, Time.fixedDeltaTime * slideFriction);
        vel.z = Mathf.Lerp(vel.z, 0, Time.fixedDeltaTime * slideFriction);
        rb.linearVelocity = vel;

        if (new Vector2(vel.x, vel.z).magnitude < stopSpeedThreshold)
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