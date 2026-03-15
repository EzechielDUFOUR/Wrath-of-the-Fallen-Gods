using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public Transform groundCheck;
    public LayerMask groundMask;
    public LayerMask environmentMask;
    public Transform cameraTransform;    

    [SerializeField] private bool isGrounded;
    [SerializeField] private float slideForce = 300f;
    private CapsuleCollider capsuleCollider;
    private Rigidbody rb;
    private float groundDistance = .01f;
    private bool isJumping;
    public bool isSliding;
    private float originalHeight;
    private float x, z;
    private Vector3 moveVelocity;
    private float slidingTimer;
    private Vector3 slideDirection;
    [SerializeField] private Vector3 groundCheckHalfExtents = new Vector3(0.22f, 0.05f, 0.22f);
    [SerializeField] private float groundCheckYOffset = 0.02f;
    [SerializeField] private float slideLockDuration = 0.25f;
    private float slideLockTimer = 0f;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        capsuleCollider = GetComponent<CapsuleCollider>();
        originalHeight = capsuleCollider.height;
    }

  
    void Update()
    {
        // Mouvements du personnage
        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");
        
        // jump 
        Vector3 boxCenter = groundCheck.position + Vector3.up * groundCheckYOffset;
        LayerMask combinedMask = groundMask | environmentMask;

        isGrounded = Physics.CheckBox(
            boxCenter,
            groundCheckHalfExtents,
            Quaternion.identity,
            combinedMask,
            QueryTriggerInteraction.Ignore
        );

        if (slideLockTimer > 0f) slideLockTimer -= Time.deltaTime;
        // RaycastHit hit;
        // isGrounded = Physics.Raycast(transform.position, Vector3.down, out hit, 1.01f, groundMask);

        // slide / crouching
        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKey(KeyCode.LeftShift)) && !isSliding && isGrounded && slideLockTimer <= 0f)
        {
            StartSlide();
        }
        if(isSliding && !Input.GetKey(KeyCode.LeftShift))
        {
            StopSlide();
        }
        if ((isGrounded || isSliding) && Input.GetButtonDown("Jump"))
        {
            StopSlide();
            slideLockTimer = slideLockDuration;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, PlayerData.Instance.jumpForce, rb.linearVelocity.z);
        }
    }

    void FixedUpdate()
    {
        // Mouvement relatif à la caméra
        Vector3 dir = Vector3.zero;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        dir = (forward * z + right * x).normalized;

        // Appliquer la vélocité seulement sur XZ, garder Y pour la gravité/saut
        moveVelocity = dir * PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
        moveVelocity.y = rb.linearVelocity.y;

        if (new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).sqrMagnitude > new Vector2(moveVelocity.x, moveVelocity.z).sqrMagnitude)
        {
            moveVelocity.x = dir.x * Mathf.Abs(rb.linearVelocity.x);
            moveVelocity.z = dir.z * Mathf.Abs(rb.linearVelocity.z);
        }

        if (isSliding && isGrounded)
        {
            SlidingMovement();
        }
        else
        {
            rb.linearVelocity = moveVelocity;
        }
    }

    void StartSlide()
    {
        isSliding = true;
        slidingTimer = 0f;
        // Clouer au sol
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        // Petit boost initial
        // rb.AddForce(slideDirection * slideForce, ForceMode.Impulse);
    }

    void StopSlide()
    {
        isSliding = false;
    }

    void SlidingMovement()
    {
        float angle = GetSlopeAngle();
        if (angle == 0 || angle == -1){
            slidingTimer += Time.fixedDeltaTime;
            float duration = 1.5f;
            float ratio = slidingTimer / duration;

            Vector3 currentVel = rb.linearVelocity;
            Vector3 targetVel = Vector3.zero;
            targetVel.y = currentVel.y;

            rb.linearVelocity = Vector3.Lerp(currentVel, targetVel, ratio * Time.fixedDeltaTime * 2f);

            rb.AddForce(Vector3.down * 2f, ForceMode.Impulse);
        }
        else if(angle > 0)
        {
            rb.AddForce(Vector3.down * .03f * angle, ForceMode.Impulse);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Vector3 boxCenter = groundCheck.position + Vector3.up * groundCheckYOffset;
        Gizmos.DrawWireCube(boxCenter, groundCheckHalfExtents * 2f);
    }

    float GetSlopeAngle()
    {
        RaycastHit hit;
        if(Physics.Raycast(groundCheck.position, Vector3.down, out hit, groundDistance, groundMask))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);
            return angle;
        }
        return 0f;
    }
}

