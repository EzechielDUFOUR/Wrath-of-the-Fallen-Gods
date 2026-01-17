using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerMovement : MonoBehaviour
{

    public Transform groundCheck;
    public LayerMask groundMask;
    public LayerMask environmentMask;
    public Transform cameraTransform;
    public CharacterData characterType;

    [SerializeField] private bool isGrounded;
    private Rigidbody rb;
    private float groundDistance = .1f;
    private bool isJumping;

    void Start()
    {
        characterType = CharacterManager.Instance.characterPicked;
        Application.targetFrameRate = 280;
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

  
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask) || Physics.CheckSphere(groundCheck.position, groundDistance, environmentMask);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, characterType.jumpForce, rb.linearVelocity.z);
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Mouvement relatif à la caméra
        Vector3 move = Vector3.zero;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        move = (forward * z + right * x).normalized;

        // Appliquer la vélocité seulement sur XZ, garder Y pour la gravité/saut
        Vector3 moveVelocity = move * characterType.moveSpeed;
        moveVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = moveVelocity;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }

}

