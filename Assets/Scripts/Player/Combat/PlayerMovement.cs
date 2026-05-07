using System.Data.Common;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    private RigidbodyConstraints constraintsBeforeStun;

    [Header("Detection Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask environmentMask;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private Vector3 groundCheckHalfExtents = new Vector3(0.22f, 0.05f, 0.22f);
    [SerializeField] private float groundCheckYOffset = 0.02f;
    [SerializeField] private float voidCheckY = -20f;

    [Header("Movement Settings")]
    [SerializeField] private Transform cameraTransform;

    [Header("State (Debug)")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isJumping;
    [SerializeField] private bool isStunned;

    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;
    private LayerMask combinedMask;
    
    [SerializeField] private Animator _animator;
    [SerializeField] private float maxAnimationSpeed;
    [SerializeField] private Transform playerModel;
    [SerializeField] private float timeToTargetSpeed = 0.15f;
    [SerializeField] private float timeToStop = 0.04f;

    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private float wallCheckRadius = 0.3f;
    [SerializeField] private LayerMask wallMask;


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
        CheckVoid();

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
            _animator.SetFloat("AnimationSpeed", maxAnimationSpeed);
        }
        _animator.SetBool("Jumping", isJumping);
        _animator.SetBool("Grounded", isGrounded);
    }

    void FixedUpdate()
    {
        if (isStunned) return;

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

        if (!isGrounded)
        {
            isJumping = false;
        }
    }

    private void CheckVoid()
    {
        if(transform.position.y <= voidCheckY) PlayerHealth.Instance.TakeDamage(99999f, transform.position);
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

    private void StandardMovement()
    {
        Vector3 inputDir = GetCameraRelativeDirection();

        float targetSpeed = PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;

        Vector3 desiredVelocity = inputDir * targetSpeed;

        // Accélération / décélération
        Vector3 currentXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float smoothTime = inputDir.sqrMagnitude > 0.001f ? timeToTargetSpeed : timeToStop;

        Vector3 velocity = Vector3.Lerp(currentXZ, desiredVelocity, Time.fixedDeltaTime / Mathf.Max(smoothTime, 0.0001f));

        // ANTI WALL SLIDE (rotate quand meme le perso mais il cancel sa vitesse donc is ok)

        if (inputDir.sqrMagnitude > 0.001f)
        {
            RaycastHit hit;

            Vector3 origin = transform.position + Vector3.up * 0.5f;

            bool touchingWall = Physics.SphereCast(origin, wallCheckRadius, inputDir, out hit, wallCheckDistance, wallMask, QueryTriggerInteraction.Ignore);

            if (touchingWall)
            {
                float towardWall = Vector3.Dot(inputDir, -hit.normal);

                if (towardWall > 0.5f)
                {
                    velocity = Vector3.zero;

                    // rotate player pour qu'il continue a regarder dans la direction du mur
                    Quaternion targetRotation = Quaternion.LookRotation(-hit.normal);
                    playerModel.rotation = Quaternion.Slerp(playerModel.rotation, targetRotation, Time.deltaTime * 10f);
                }
            }
        }

        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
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
    }
}