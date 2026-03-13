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
    private float groundDistance = .1f;
    private bool isJumping;
    public bool isSliding;
    private float originalHeight;
    private float x, z;
    private Vector3 moveVelocity;
    private float slidingTimer;
    private Vector3 slideDirection;
    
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
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask) || Physics.CheckSphere(groundCheck.position, groundDistance, environmentMask);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, PlayerData.Instance.jumpForce, rb.linearVelocity.z);
        }

        // slide / crouching
        if(isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.LeftControl) && !isSliding)
            {
                StartSlide(); 
            }
        }
        if(isSliding && !Input.GetKey(KeyCode.LeftControl))
        {
            StopSlide();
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

        if (isSliding)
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

        // On capture la direction actuelle du mouvement pour ne pas qu'elle change si on tourne la caméra
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        slideDirection = forward.normalized * z + cameraTransform.right.normalized * x;
        
        // Si le joueur ne bouge pas, on le fait glisser vers l'avant par défaut
        if (slideDirection.magnitude < 0.1f) slideDirection = forward.normalized;
        
        // Clouer au sol
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);

        // Petit boost initial
        rb.AddForce(slideDirection * slideForce, ForceMode.Impulse);
    }

    void StopSlide()
    {
        isSliding = false;
    }

    void SlidingMovement()
    {
        slidingTimer += Time.fixedDeltaTime;
        
        // On définit une durée de glissade (ex: 1.5 seconde)
        float duration = 1.5f;
        float ratio = slidingTimer / duration;

        if (ratio >= 1f)
        {
            StopSlide();
            return;
        }

        // On réduit la vitesse actuelle progressivement vers 0 (sur X et Z uniquement)
        Vector3 currentVel = rb.linearVelocity;
        Vector3 targetVel = Vector3.zero;
        targetVel.y = currentVel.y; // On garde la gravité

        // On applique un freinage progressif (Lerp)
        rb.linearVelocity = Vector3.Lerp(currentVel, targetVel, ratio * Time.fixedDeltaTime * 2f);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}

