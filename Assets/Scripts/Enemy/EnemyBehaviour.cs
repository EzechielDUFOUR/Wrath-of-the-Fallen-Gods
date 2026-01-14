using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    private Rigidbody rb;
    private Vector3 target, direction;
    public Transform player;
    [SerializeField] private float enemyVelocity = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        target = player.position;
        direction = (target - transform.position).normalized;
        rb.linearVelocity = new Vector3(direction.x * enemyVelocity, rb.linearVelocity.y, direction.z * enemyVelocity);
    }
}
